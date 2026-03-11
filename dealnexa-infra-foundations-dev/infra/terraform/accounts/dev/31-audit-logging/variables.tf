variable "aws_region" {
  type        = string
  description = "AWS region for this stack."
}

variable "account_id" {
  type        = string
  description = "AWS account id where the resources will be created."
}

variable "environment" {
  type        = string
  description = "Deployment environment (dev|prod)."
}

variable "repository" {
  type        = string
  description = "Repository name (not URL)."
}

variable "service_name" {
  type        = string
  description = "Service name for tagging."
}

variable "owner" {
  type        = string
  description = "Owner/team responsible (tag value)."
}

variable "cost_center" {
  type        = string
  description = "Cost center (tag value)."
}

variable "criticality" {
  type        = string
  description = "Business impact (low|medium|high)."
}

variable "additional_tags" {
  type        = map(string)
  default     = {}
  description = "Additional tags to merge with defaults"
}

variable "retention_days" {
  type        = number
  description = "Lifecycle expiration in days for CloudTrail objects."
}