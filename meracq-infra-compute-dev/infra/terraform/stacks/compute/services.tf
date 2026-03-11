############################
# monolith-api
############################

resource "aws_ecs_service" "monolith_api" {
  name            = "${local.name_prefix}-monolith-api"
  cluster         = aws_ecs_cluster.this.id
  task_definition = aws_ecs_task_definition.monolith_api.arn
  desired_count   = var.monolith_api_desired_count
  launch_type     = "FARGATE"

  network_configuration {
    subnets          = local.private_subnet_ids
    security_groups  = [local.sg_app_id]
    assign_public_ip = false
  }

  load_balancer {
    target_group_arn = aws_lb_target_group.monolith_api.arn
    container_name   = "monolith-api"
    container_port   = var.monolith_api_port
  }

  # Ignore task_definition changes so CI/CD image deployments are not
  # overwritten on the next terraform apply.
  lifecycle {
    ignore_changes = [task_definition]
  }

  depends_on = [aws_lb_listener.http]
}

############################
# api-gateway
############################

resource "aws_ecs_service" "api_gateway" {
  name            = "${local.name_prefix}-api-gateway"
  cluster         = aws_ecs_cluster.this.id
  task_definition = aws_ecs_task_definition.api_gateway.arn
  desired_count   = var.api_gateway_desired_count
  launch_type     = "FARGATE"

  network_configuration {
    subnets          = local.private_subnet_ids
    security_groups  = [local.sg_app_id]
    assign_public_ip = false
  }

  load_balancer {
    target_group_arn = aws_lb_target_group.api_gateway.arn
    container_name   = "api-gateway"
    container_port   = var.api_gateway_port
  }

  lifecycle {
    ignore_changes = [task_definition]
  }

  depends_on = [aws_lb_listener.http]
}
