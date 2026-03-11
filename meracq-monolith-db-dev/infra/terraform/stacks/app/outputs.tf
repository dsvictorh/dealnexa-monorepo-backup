output "db_endpoint" {
  description = "RDS endpoint (hostname:port)."
  value       = local.db_instance.endpoint
}

output "db_address" {
  description = "RDS hostname."
  value       = local.db_instance.address
}

output "db_port" {
  description = "RDS port."
  value       = local.db_instance.port
}

output "db_name" {
  description = "Database name."
  value       = var.db_name
}

output "db_parameter_group_name" {
  description = "Parameter group name."
  value       = aws_db_parameter_group.postgres.name
}

output "db_admin_secret_name" {
  description = "Secrets Manager secret name for DB admin credentials."
  value       = aws_secretsmanager_secret.db_admin.name
}

output "db_admin_secret_arn" {
  description = "Secrets Manager secret ARN that holds admin credentials."
  value       = aws_secretsmanager_secret.db_admin.arn
}

output "db_app_secret_name" {
  description = "Secrets Manager secret name for DB app-user credentials."
  value       = aws_secretsmanager_secret.db_app_user.name
}

output "db_app_secret_arn" {
  description = "Secrets Manager secret ARN for DB app-user credentials."
  value       = aws_secretsmanager_secret.db_app_user.arn
}