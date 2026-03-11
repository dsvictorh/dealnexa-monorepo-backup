variable "aws_region" {
  description = "AWS region to deploy foundational resources."
  type        = string
  default     = "us-east-1"
}

variable "aws_account_id" {
  description = "Environment name used for tagging."
  type        = string
  default     = "prod"
}

variable "github_org" {
  description = "GitHub organization name."
  type        = string
}

variable "foundations_repo" {
  description = "Name of the foundations repository."
  type        = string
}

variable "apps_repos" {
  description = "List of app repositories allowed to assume the apps-shared role."
  type        = list(string)
}

variable "apps_allow_all_org_repos" {
  description = "If true, allows any repository in the GitHub organization to use apps roles (ignores apps_repos list). Uses wildcard pattern: repo:org/*:*"
  type        = bool
  default     = false
}

# APPLY roles (existing inputs, but we will rename values in tfvars)
variable "role_name_foundations" {
  description = "Name of the foundations role (apply)."
  type        = string
}

variable "role_name_apps" {
  description = "Name of the apps role (apply)."
  type        = string
}

# NEW: PLAN roles (for pull_request plans)
variable "role_name_foundations_plan" {
  description = "Name of the foundations plan role (PR plan)."
  type        = string
}

variable "role_name_apps_plan" {
  description = "Name of the apps plan role (PR plan)."
  type        = string
}

variable "dev_branch_patterns" {
  description = "List of branch patterns that are considered development branches."
  type        = list(string)
}

variable "prod_branch_patterns" {
  description = "List of branch patterns that are considered production branches."
  type        = list(string)
}

variable "iam_role_prefixes_allowed" {
  description = "List of IAM role prefixes allowed to be assumed by GitHub OIDC."
  type        = list(string)
}

variable "role_name_codebuild_trigger" {
  description = "Name of the CodeBuild trigger role."
  type        = string
  default     = ""
}

variable "foundations_apply_environments" {
  description = "GitHub Actions environment names to allow on the foundations APPLY role trust policy."
  type        = list(string)
  default     = []
}
