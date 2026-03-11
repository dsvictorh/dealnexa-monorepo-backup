



# CodeBuild and migration-specific variables
variable "db_admin_secret_name" {
  type        = string
  description = "Secrets Manager secret name that contains admin credentials JSON: {\"username\":\"...\",\"password\":\"...\"}"
}

variable "db_app_secret_name" {
  type        = string
  description = "Secrets Manager secret name for app user credentials JSON: {\"username\":\"...\",\"password\":\"...\"}. Owned by the app stack. Leave empty until the app stack has been deployed."
  default     = ""
}

variable "db_gateway_secret_name" {
  type        = string
  description = "Secrets Manager secret name for gateway user credentials JSON: {\"username\":\"...\",\"password\":\"...\"}. Owned by the app stack. Leave empty until the app stack has been deployed."
  default     = ""
}

variable "db_migrate_env" {
  type        = string
  description = "Migration config env for the tooling. Example: development | production"
}

variable "db_instance_id" {
  type        = string
  description = "RDS instance identifier. Example: meracq-meracq-monolith-db-dev"
}

variable "codebuild_compute_type" {
  type        = string
  description = "CodeBuild compute type"
  default     = "BUILD_GENERAL1_SMALL"
}

variable "codebuild_image" {
  type        = string
  description = "CodeBuild image"
  default     = "public.ecr.aws/docker/library/node:24"
}

variable "codestar_connection_arn" {
  type        = string
  description = "ARN of CodeStar Connection to GitHub"
}

variable "github_org" {
  type        = string
  description = "GitHub organization slug"
  default     = "deal-nexa"
}

variable "gha_oidc_role_name" {
  type        = string
  description = "Name of the GitHub Actions OIDC IAM role that runs this Terraform stack. Used to grant codestar-connections:UseConnection so Terraform can create CodeBuild projects that reference the connection."
}