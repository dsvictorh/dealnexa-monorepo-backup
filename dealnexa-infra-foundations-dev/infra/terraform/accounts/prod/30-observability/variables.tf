variable "aws_region" {
  description = "AWS region for this stack."
  type        = string
}

variable "account_id" {
  description = "AWS account ID where this stack is applied."
  type        = string
}

variable "environment" {
  description = "Environment name (dev/prod)."
  type        = string
}

variable "retention_days" {
  description = "Retention (expiration) in days for VPC Flow Logs objects stored in S3."
  type        = number
}

variable "network_state_bucket" {
  description = "S3 bucket name that stores Terraform state for networking (20-networking) for this account."
  type        = string
}

variable "network_state_key" {
  description = "S3 key/path to the Terraform state file for networking (20-networking)."
  type        = string
}

variable "network_state_lock_table" {
  description = "DynamoDB table used for Terraform state locking (not strictly required for read-only remote_state, but kept for consistency)."
  type        = string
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
