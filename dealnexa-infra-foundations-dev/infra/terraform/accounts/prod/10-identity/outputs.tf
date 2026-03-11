output "oidc_provider_arn" {
  value = module.github_oidc.oidc_provider_arn
}

output "role_foundations_arn" {
  value = module.github_oidc.role_foundations_arn
}

output "role_apps_arn" {
  value = module.github_oidc.role_apps_arn
}

# NEW: PLAN role ARNs (PR plan)
output "role_foundations_plan_arn" {
  value = module.github_oidc.role_foundations_plan_arn
}

output "role_apps_plan_arn" {
  value = module.github_oidc.role_apps_plan_arn
}

output "role_codebuild_trigger_arn" {
  value = module.github_oidc.role_codebuild_trigger_arn
}
