output "cluster_name" {
  description = "ECS cluster name."
  value       = aws_ecs_cluster.this.name
}

output "cluster_arn" {
  description = "ECS cluster ARN."
  value       = aws_ecs_cluster.this.arn
}

output "alb_dns_name" {
  description = "ALB DNS name. Use this to reach the platform."
  value       = aws_lb.this.dns_name
}

output "alb_arn" {
  description = "ALB ARN."
  value       = aws_lb.this.arn
}

output "monolith_api_connection_string_secret_name" {
  description = "Secrets Manager secret name for monolith-api DB connection string. Populate after DB deploy."
  value       = aws_secretsmanager_secret.monolith_api_connection_string.name
}

output "api_gateway_connection_string_secret_name" {
  description = "Secrets Manager secret name for api-gateway DB connection string. Populate after DB deploy."
  value       = aws_secretsmanager_secret.api_gateway_connection_string.name
}
