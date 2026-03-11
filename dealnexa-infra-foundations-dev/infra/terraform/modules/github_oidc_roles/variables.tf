variable "aws_account_id" {
  description = "AWS Account ID (used for IAM ARN scoping)."
  type        = string
}

variable "github_org" {
  description = "GitHub organization name (e.g., deal-nexa)."
  type        = string
}

variable "foundations_repo" {
  description = "Foundations repo name only (e.g., dealnexa-infra-foundations)."
  type        = string
}

variable "apps_repos" {
  description = "List of app repos (repo names only) allowed to assume the apps role. Ignored if apps_allow_all_org_repos is true."
  type        = list(string)
}

variable "apps_allow_all_org_repos" {
  description = "If true, allows any repository in the GitHub organization to use apps roles (ignores apps_repos list). Uses wildcard pattern: repo:org/*:*"
  type        = bool
  default     = false
}

variable "dev_branch_patterns" {
  description = "Allowed branches for dev roles. Supports wildcards (e.g. release/*)."
  type        = list(string)
  default     = ["dev", "release/*"]
}

variable "prod_branch_patterns" {
  description = "Allowed branches for prod roles."
  type        = list(string)
  default     = ["master"]
}

variable "is_prod" {
  description = "If true, use prod branch patterns; else use dev branch patterns."
  type        = bool
}

# APPLY role names
variable "role_name_foundations" {
  description = "Role name for the foundations APPLY role."
  type        = string
}

variable "role_name_apps" {
  description = "Role name for the apps APPLY role."
  type        = string
}

# PLAN role names (optional; if empty, plan role is not created)
variable "role_name_foundations_plan" {
  description = "Optional role name for PR plan role (foundations). If empty, it will not be created."
  type        = string
  default     = ""
}

variable "role_name_apps_plan" {
  description = "Optional role name for PR plan role (apps). If empty, it will not be created."
  type        = string
  default     = ""
}

# Workflow ref hardening for PLAN roles (recommended)
variable "enforce_job_workflow_ref" {
  description = "If true, PLAN roles will require token.actions.githubusercontent.com:job_workflow_ref to match allowed workflow file(s)."
  type        = bool
  default     = true
}

variable "plan_workflow_files_dev" {
  description = "Allowed workflow file names for DEV plan jobs (e.g., infra-terraform-plan-dev.yml)."
  type        = list(string)
  default     = ["infra-terraform-plan-dev.yml"]
}

variable "plan_workflow_files_prod" {
  description = "Allowed workflow file names for PROD plan jobs (e.g., infra-terraform-plan-prod.yml)."
  type        = list(string)
  default     = ["infra-terraform-plan-prod.yml"]
}

variable "attach_admin_to_foundations" {
  description = "If true, attach AdministratorAccess to foundations roles (practical for foundations)."
  type        = bool
  default     = true
}

variable "attach_poweruser_to_apps" {
  description = "If true, attach PowerUserAccess to apps roles (common baseline)."
  type        = bool
  default     = true
}

variable "iam_role_prefixes_allowed" {
  description = "Role/Policy name prefixes that apps roles are allowed to manage (scoped IAM write for Terraform)."
  type        = list(string)
  default     = ["dnx-", "meracq-"]
}

# CodeBuild trigger role (optional; if empty, it will not be created)
variable "role_name_codebuild_trigger" {
  description = "Optional role name for CodeBuild trigger role (used by workflows to trigger CodeBuild projects). If empty, it will not be created."
  type        = string
  default     = ""
}

variable "codebuild_trigger_branch_patterns" {
  description = "Branch patterns allowed for CodeBuild trigger role. If empty, uses dev_branch_patterns for dev and prod_branch_patterns for prod."
  type        = list(string)
  default     = []
}

variable "foundations_apply_environments" {
  description = "GitHub Actions environment names (e.g. [\"prod\"]) to allow on the foundations APPLY role. Required when the workflow job uses `environment:` — GitHub replaces the ref-based sub claim with an environment-based one in that case."
  type        = list(string)
  default     = []
}
