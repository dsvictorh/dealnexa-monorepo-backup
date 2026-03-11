############################
# ALB → App ingress rules
# sg_app only allows self-ingress by default; add per-port rules here so the
# ALB health checks and forwarded traffic can reach the ECS containers.
############################

resource "aws_vpc_security_group_ingress_rule" "alb_to_monolith_api" {
  security_group_id            = local.sg_app_id
  referenced_security_group_id = aws_security_group.alb.id
  from_port                    = var.monolith_api_port
  to_port                      = var.monolith_api_port
  ip_protocol                  = "tcp"
  description                  = "ALB to monolith-api"
}

resource "aws_vpc_security_group_ingress_rule" "alb_to_api_gateway" {
  security_group_id            = local.sg_app_id
  referenced_security_group_id = aws_security_group.alb.id
  from_port                    = var.api_gateway_port
  to_port                      = var.api_gateway_port
  ip_protocol                  = "tcp"
  description                  = "ALB to api-gateway"
}

############################
# ALB Security Group
############################

resource "aws_security_group" "alb" {
  name        = "${local.name_prefix}-alb"
  description = "ALB: inbound HTTP from internet, egress to app security group."
  vpc_id      = local.vpc_id

  ingress {
    description = "HTTP from internet"
    from_port   = 80
    to_port     = 80
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
  }

  egress {
    description     = "To ECS tasks (app security group)"
    from_port       = 0
    to_port         = 0
    protocol        = "-1"
    security_groups = [local.sg_app_id]
  }
}

############################
# Application Load Balancer
############################

resource "aws_lb" "this" {
  name                       = "${local.name_prefix}-alb"
  internal                   = var.alb_internal
  load_balancer_type         = "application"
  security_groups            = [aws_security_group.alb.id]
  subnets                    = local.public_subnet_ids
  drop_invalid_header_fields = true
}

############################
# Target Groups
############################

resource "aws_lb_target_group" "monolith_api" {
  name        = "${local.name_prefix}-monolith-api"
  port        = var.monolith_api_port
  protocol    = "HTTP"
  target_type = "ip"
  vpc_id      = local.vpc_id

  health_check {
    path                = "/health"
    matcher             = "200"
    interval            = 30
    healthy_threshold   = 2
    unhealthy_threshold = 3
  }
}

resource "aws_lb_target_group" "api_gateway" {
  name        = "${local.name_prefix}-api-gateway"
  port        = var.api_gateway_port
  protocol    = "HTTP"
  target_type = "ip"
  vpc_id      = local.vpc_id

  health_check {
    path                = "/"
    matcher             = "200-404"
    interval            = 30
    healthy_threshold   = 2
    unhealthy_threshold = 3
  }
}

############################
# HTTP Listener
# Default: forward to monolith-api
############################

resource "aws_lb_listener" "http" {
  load_balancer_arn = aws_lb.this.arn
  port              = 80
  protocol          = "HTTP"

  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.monolith_api.arn
  }
}

############################
# Listener Rules — API Gateway paths
############################

resource "aws_lb_listener_rule" "api_gateway" {
  listener_arn = aws_lb_listener.http.arn
  priority     = 10

  action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.api_gateway.arn
  }

  condition {
    path_pattern {
      values = ["/sessions/*", "/users/*", "/webhooks/*"]
    }
  }
}
