resource "aws_cloudwatch_log_group" "monolith_api" {
  name              = "/ecs/${local.name_prefix}/monolith-api"
  retention_in_days = var.log_retention_days
}

resource "aws_cloudwatch_log_group" "api_gateway" {
  name              = "/ecs/${local.name_prefix}/api-gateway"
  retention_in_days = var.log_retention_days
}
