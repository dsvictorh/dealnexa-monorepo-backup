locals {
  codebuild_log_group_name = "/dnx/${var.environment}/${var.app_group}/${var.service_name}/codebuild/migrations"
}

resource "aws_cloudwatch_log_group" "codebuild_migrations" {
  name              = local.codebuild_log_group_name
  retention_in_days = 30
  tags              = local.tags
}