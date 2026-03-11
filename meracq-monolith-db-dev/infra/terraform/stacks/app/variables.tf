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

# Foundations relational platform state key (for data sources)
variable "foundations_relational_platform_state_key" {
  type        = string
  description = "Key for 40-relational-platform stack state."
}

# RDS core
variable "db_name" {
  type        = string
  description = "Initial database name."
  default     = "meracq"
}

variable "db_admin_username" {
  type        = string
  description = "Admin username for the DB instance."
}

variable "db_app_username" {
  type        = string
  description = "Application DB username (the read-write role granted to the API)."
  default     = "meracq_api_rw"
}

variable "db_gateway_username" {
  type        = string
  description = "Application DB username for the API Gateway service."
  default     = "meracq_gateway_rw"
}

variable "db_instance_class" {
  type        = string
  description = "RDS instance class."
}

variable "db_allocated_storage_gb" {
  type        = number
  description = "Allocated storage in GB."
}

variable "db_max_allocated_storage_gb" {
  type        = number
  description = "Max allocated storage in GB (autoscaling)."
}

variable "db_multi_az" {
  type        = bool
  description = "Multi-AZ for HA (prod recommended true)."
}

variable "db_backup_retention_days" {
  type        = number
  description = "Backup retention in days."
}

variable "db_deletion_protection" {
  type        = bool
  description = "Deletion protection (prod recommended true)."
}

variable "db_apply_immediately" {
  type        = bool
  description = "Apply changes immediately (dev ok true, prod usually false)."
}

variable "db_publicly_accessible" {
  type        = bool
  description = "Should be false (private subnets)."
  default     = false
}

variable "db_port" {
  type        = number
  description = "Postgres port."
  default     = 5432
}

variable "engine_version" {
  type        = string
  description = "PostgreSQL engine version for RDS (e.g., 18.2)."
}

variable "rds_force_ssl" {
  type        = number
  description = "Parameter rds.force_ssl (0 or 1). For now set 0."
  default     = 0
}

variable "prevent_destroy" {
  type        = bool
  description = "If true, Terraform will prevent destroying the RDS instance."
  default     = true
}