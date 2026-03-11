############################
# monolith-api
############################

resource "aws_ecs_task_definition" "monolith_api" {
  family                   = "${local.name_prefix}-monolith-api"
  requires_compatibilities = ["FARGATE"]
  network_mode             = "awsvpc"
  cpu                      = var.monolith_api_cpu
  memory                   = var.monolith_api_memory
  execution_role_arn       = aws_iam_role.ecs_task_execution.arn

  volume {
    name = "tmp"
  }

  container_definitions = jsonencode([
    {
      name      = "monolith-api"
      image     = "${local.ecr_monolith_api_url}:${var.monolith_api_image_tag}"
      essential = true

      readonlyRootFilesystem = true

      portMappings = [
        {
          containerPort = var.monolith_api_port
          protocol      = "tcp"
        }
      ]

      mountPoints = [
        {
          sourceVolume  = "tmp"
          containerPath = "/tmp"
          readOnly      = false
        }
      ]

      environment = [
        { name = "ASPNETCORE_ENVIRONMENT", value = "deployment" },
        { name = "ASPNETCORE_URLS", value = "http://+:${var.monolith_api_port}" },
        { name = "App__AppEnvironment", value = var.environment },
        { name = "CORS__Origins", value = var.cors_origins },
        { name = "JWT__Issuer", value = var.jwt_issuer },
        { name = "JWT__Audience", value = var.jwt_audience },
      ]

      secrets = [
        {
          name      = "ConnectionStrings__MeracqMonolithDb"
          valueFrom = aws_secretsmanager_secret.monolith_api_connection_string.arn
        }
      ]

      logConfiguration = {
        logDriver = "awslogs"
        options = {
          awslogs-group         = aws_cloudwatch_log_group.monolith_api.name
          awslogs-region        = var.aws_region
          awslogs-stream-prefix = "ecs"
        }
      }
    }
  ])
}

############################
# api-gateway
############################

resource "aws_ecs_task_definition" "api_gateway" {
  family                   = "${local.name_prefix}-api-gateway"
  requires_compatibilities = ["FARGATE"]
  network_mode             = "awsvpc"
  cpu                      = var.api_gateway_cpu
  memory                   = var.api_gateway_memory
  execution_role_arn       = aws_iam_role.ecs_task_execution.arn

  volume {
    name = "tmp"
  }

  container_definitions = jsonencode([
    {
      name      = "api-gateway"
      image     = "${local.ecr_api_gateway_url}:${var.api_gateway_image_tag}"
      essential = true

      readonlyRootFilesystem = true

      portMappings = [
        {
          containerPort = var.api_gateway_port
          protocol      = "tcp"
        }
      ]

      mountPoints = [
        {
          sourceVolume  = "tmp"
          containerPath = "/tmp"
          readOnly      = false
        }
      ]

      environment = [
        { name = "ASPNETCORE_ENVIRONMENT", value = "deployment" },
        { name = "ASPNETCORE_URLS", value = "http://+:${var.api_gateway_port}" },
        { name = "App__AppEnvironment", value = var.environment },
        { name = "JWT__Issuer", value = var.jwt_issuer },
        { name = "JWT__Audience", value = var.jwt_audience },
        { name = "Kafka__BootstrapServers", value = var.kafka_bootstrap_servers },
      ]

      secrets = [
        {
          name      = "ConnectionStrings__MeracqMonolithDb"
          valueFrom = aws_secretsmanager_secret.api_gateway_connection_string.arn
        }
      ]

      logConfiguration = {
        logDriver = "awslogs"
        options = {
          awslogs-group         = aws_cloudwatch_log_group.api_gateway.name
          awslogs-region        = var.aws_region
          awslogs-stream-prefix = "ecs"
        }
      }
    }
  ])
}
