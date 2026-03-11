############################
# Read DB credentials from meracq-monolith-db secrets
#
# The DB stack stores credentials at a predictable path derived from its
# app_group (meracq) and app_name (meracq-monolith-db). We read them here
# so the connection strings stay in sync automatically on every apply.
############################

data "aws_secretsmanager_secret_version" "db_app_user" {
  secret_id = "/dnx/${var.environment}/meracq/meracq-monolith-db/postgres/app"
}

data "aws_secretsmanager_secret_version" "db_gateway_user" {
  secret_id = "/dnx/${var.environment}/meracq/meracq-monolith-db/postgres/gateway-app"
}

locals {
  _db_app_creds     = jsondecode(data.aws_secretsmanager_secret_version.db_app_user.secret_string)
  _db_gateway_creds = jsondecode(data.aws_secretsmanager_secret_version.db_gateway_user.secret_string)
}

############################
# ECS DB connection string secrets
#
# Assembled automatically from meracq-monolith-db credentials + db_address.
# Re-running terraform apply keeps these in sync — no manual update required.
############################

resource "aws_secretsmanager_secret" "monolith_api_connection_string" {
  name        = "/dnx/${var.environment}/${var.app_group}/${var.app_name}/ecs/monolith-api/db-connection"
  description = "Full Npgsql connection string for monolith-api ECS service (${var.environment})."
}

resource "aws_secretsmanager_secret_version" "monolith_api_connection_string" {
  secret_id     = aws_secretsmanager_secret.monolith_api_connection_string.id
  secret_string = "Host=${var.db_address};Port=${var.db_port};Database=${var.db_name};Username=${local._db_app_creds.username};Password=${local._db_app_creds.password}"
}

resource "aws_secretsmanager_secret" "api_gateway_connection_string" {
  name        = "/dnx/${var.environment}/${var.app_group}/${var.app_name}/ecs/api-gateway/db-connection"
  description = "Full Npgsql connection string for api-gateway ECS service (${var.environment})."
}

resource "aws_secretsmanager_secret_version" "api_gateway_connection_string" {
  secret_id     = aws_secretsmanager_secret.api_gateway_connection_string.id
  secret_string = "Host=${var.db_address};Port=${var.db_port};Database=${var.db_name};Username=${local._db_gateway_creds.username};Password=${local._db_gateway_creds.password}"
}
