variable "aws_region" {
  type        = string
  description = "AWS region for this stack"
}

variable "environment" {
  type        = string
  description = "Environment name (dev/prod)"
}

variable "owner" {
  type        = string
  description = "Owner tag for resources"
}

variable "cost_center" {
  type        = string
  description = "Cost center tag"
}

variable "criticality" {
  type        = string
  description = "Criticality level"
}

variable "repository" {
  type        = string
  description = "Repository URL"
}

variable "service_name" {
  type        = string
  description = "Service name for resource grouping"
}

variable "additional_tags" {
  type        = map(string)
  default     = {}
  description = "Additional tags to merge with defaults"
}

variable "connection_name" {
  type        = string
  description = "Name for the CodeStar Connection to GitHub"
}

# ------------------------------------------------------------------------
# Automation Roles for CodeStar Connection Access
# ------------------------------------------------------------------------
# List of automation IAM role names (e.g., OIDC roles) that get direct policy attachment.
# Note: Do NOT include SSO roles here - they are AWS-managed and cannot have policies attached.
# SSO users will automatically be able to assume the '{connection_name}-user' role.
# ------------------------------------------------------------------------

variable "automation_role_names" {
  type        = list(string)
  description = "List of automation IAM role names (e.g., OIDC roles) to grant direct CodeStar Connection access"
  default     = []
}

# ------------------------------------------------------------------------
# CodeBuild Service Roles for Connection Access
# ------------------------------------------------------------------------
# AWS enforces that the CodeBuild service_role itself holds UseConnection
# on the connection ARN — not just the caller creating the project.
# List the CodeBuild service role names (defined in app repos) here so
# Foundations attaches the connection policy to them with least privilege.
# ------------------------------------------------------------------------

variable "codebuild_service_role_names" {
  type        = list(string)
  description = "CodeBuild service role names that require UseConnection on this connection (e.g. migrations build role)"
  default     = []
}
