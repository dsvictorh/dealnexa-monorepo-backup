module "github_oidc" {
  source = "../../../modules/github_oidc_roles"

  aws_account_id = var.aws_account_id

  github_org               = var.github_org
  foundations_repo         = var.foundations_repo
  apps_repos               = var.apps_repos
  apps_allow_all_org_repos = var.apps_allow_all_org_repos

  # PROD stack
  is_prod              = true
  dev_branch_patterns  = var.dev_branch_patterns
  prod_branch_patterns = var.prod_branch_patterns

  foundations_apply_environments = var.foundations_apply_environments

  # APPLY roles
  role_name_foundations = var.role_name_foundations
  role_name_apps        = var.role_name_apps

  # PLAN roles (PR plan)
  role_name_foundations_plan = var.role_name_foundations_plan
  role_name_apps_plan        = var.role_name_apps_plan

  iam_role_prefixes_allowed = var.iam_role_prefixes_allowed

  # CodeBuild trigger role
  role_name_codebuild_trigger = var.role_name_codebuild_trigger

  # Practical v1:
  attach_admin_to_foundations = true
  attach_poweruser_to_apps    = true
}
