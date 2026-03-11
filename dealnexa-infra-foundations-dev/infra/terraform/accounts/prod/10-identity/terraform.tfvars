aws_region     = "us-east-1"
aws_account_id = "077437902091"

github_org = "deal-nexa"

foundations_repo = "dealnexa-infra-foundations"

apps_repos = [
  "meracq-microservice-api-gateway",
  "meracq-microservice-auth",
  "meracq-microservice-payment",
  "meracq-monolith-api",
  "meracq-web",
  "meracq-monolith-db"
]

# Allow any repository in the organization to use apps roles (dev environment)
apps_allow_all_org_repos = true

# APPLY roles (renamed for consistency)
role_name_foundations = "dnx-prod-gha-oidc-foundations-apply"
role_name_apps        = "dnx-prod-gha-oidc-apps-apply"

# PLAN roles (new; used by pull_request plan workflows)
role_name_foundations_plan = "dnx-prod-gha-oidc-foundations-plan"
role_name_apps_plan        = "dnx-prod-gha-oidc-apps-plan"

# Branch patterns (prod enforces master for apply; dev patterns are still defined but unused when is_prod=true)
dev_branch_patterns  = ["dev", "release/*"]
prod_branch_patterns = ["master"]

iam_role_prefixes_allowed = ["dnx-", "meracq-"]

# CodeBuild trigger role (used by workflows to trigger CodeBuild projects)
role_name_codebuild_trigger = "dnx-prod-gha-oidc-codebuild-trigger"

# Allow the foundations apply workflow job that uses `environment: prod`
# (GitHub replaces the ref-based OIDC sub with an environment-based one in that case)
foundations_apply_environments = ["prod"]
