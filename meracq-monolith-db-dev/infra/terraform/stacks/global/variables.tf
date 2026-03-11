variable "aws_region" {
  type        = string
  description = "AWS region (single-region baseline)."
  default     = "us-east-1"
}

variable "environment" {
  type        = string
  description = "Environment name. Expected: dev | prod"
}

variable "repository" {
  type        = string
  description = "GitHub repository name (for tagging)."
  default     = "meracq-monolith-db"
}

variable "service_name" {
  type        = string
  description = "Service name used for tagging and naming."
  default     = "meracq-monolith-db"
}

variable "owner" {
  type        = string
  description = "Tag Owner."
  default     = "platform"
}

variable "cost_center" {
  type        = string
  description = "Tag CostCenter."
  default     = "platform"
}

variable "criticality" {
  type        = string
  description = "Tag Criticality. dev=medium, prod=high (recommended)."
}

# App identifiers (for naming + state key convention)
variable "app_group" {
  type        = string
  description = "Main app name / app-group (NOT an org). Example: meracq"
}

variable "app_name" {
  type        = string
  description = "Repository/app name. Example: meracq-monolith-db"
}

# Remote state: foundations backend bucket 
variable "foundations_state_bucket" {
  type        = string
  description = "S3 bucket where foundations states live (per env/account)."
}

variable "foundations_state_region" {
  type        = string
  description = "Region of the foundations state bucket."
  default     = "us-east-1"
}

# Foundations state keys (explicit, no workspaces)
variable "foundations_key_prefix" {
  type        = string
  description = "Prefix for foundations state keys."
  default     = "foundations"
}

variable "foundations_network_security_state_key" {
  type        = string
  description = "Key for 22-network-security stack state."
}
