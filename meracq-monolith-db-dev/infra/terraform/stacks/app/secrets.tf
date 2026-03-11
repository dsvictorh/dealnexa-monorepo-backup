############################
# Database admin credentials
############################

resource "aws_secretsmanager_secret" "db_admin" {
  name        = "/dnx/${var.environment}/${var.app_group}/${var.app_name}/postgres/admin"
  description = "Admin credentials for ${var.app_group}-${var.app_name} (${var.environment}) PostgreSQL RDS instance."
}

resource "random_password" "db_admin" {
  length           = 32
  special          = true
  override_special = "!#$%&*()-_=+[]{}<>:?"
}

resource "aws_secretsmanager_secret_version" "db_admin" {
  secret_id = aws_secretsmanager_secret.db_admin.id

  secret_string = jsonencode({
    username = var.db_admin_username
    password = random_password.db_admin.result
  })
}

data "aws_secretsmanager_secret_version" "db_admin_current" {
  secret_id  = aws_secretsmanager_secret.db_admin.id
  depends_on = [aws_secretsmanager_secret_version.db_admin]
}

############################
# Database app-user credentials (meracq_api_rw)
############################

resource "random_password" "db_app_user" {
  length           = 32
  special          = true
  override_special = "!#%&*()-_=+[]:?"
}

resource "aws_secretsmanager_secret" "db_app_user" {
  name        = "/dnx/${var.environment}/${var.app_group}/${var.app_name}/postgres/app"
  description = "Application DB credentials for ${var.app_group}-${var.app_name} (${var.environment}) PostgreSQL RDS instance (user: ${var.db_app_username})."
}

resource "aws_secretsmanager_secret_version" "db_app_user" {
  secret_id = aws_secretsmanager_secret.db_app_user.id

  secret_string = jsonencode({
    username = var.db_app_username
    password = random_password.db_app_user.result
  })

  lifecycle {
    ignore_changes = [secret_string]
  }
}

############################
# Database gateway-user credentials (meracq_gateway_rw)
############################

resource "random_password" "db_gateway_user" {
  length           = 32
  special          = true
  override_special = "!#%&*()-_=+[]:?"
}

resource "aws_secretsmanager_secret" "db_gateway_user" {
  name        = "/dnx/${var.environment}/${var.app_group}/${var.app_name}/postgres/gateway-app"
  description = "Application DB credentials for ${var.app_group}-${var.app_name} (${var.environment}) PostgreSQL RDS instance (user: ${var.db_gateway_username})."
}

resource "aws_secretsmanager_secret_version" "db_gateway_user" {
  secret_id = aws_secretsmanager_secret.db_gateway_user.id

  secret_string = jsonencode({
    username = var.db_gateway_username
    password = random_password.db_gateway_user.result
  })

  lifecycle {
    ignore_changes = [secret_string]
  }
}