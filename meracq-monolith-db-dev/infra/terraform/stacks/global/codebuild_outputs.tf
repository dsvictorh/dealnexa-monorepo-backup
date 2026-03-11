output "codebuild_migrations_project_name" {
  value = aws_codebuild_project.migrations.name
}

output "codebuild_migrations_project_arn" {
  value = aws_codebuild_project.migrations.arn
}

output "codebuild_migrations_log_group_name" {
  value = aws_cloudwatch_log_group.codebuild_migrations.name
}