output "oidc_provider_arn" {
  value = aws_iam_openid_connect_provider.github.arn
}

output "role_foundations_arn" {
  value = aws_iam_role.foundations.arn
}

output "role_apps_arn" {
  value = aws_iam_role.apps.arn
}

# optional outputs; null if not created
output "role_foundations_plan_arn" {
  value = try(aws_iam_role.foundations_plan[0].arn, null)
}

output "role_apps_plan_arn" {
  value = try(aws_iam_role.apps_plan[0].arn, null)
}

output "role_codebuild_trigger_arn" {
  value = try(aws_iam_role.codebuild_trigger[0].arn, null)
}
