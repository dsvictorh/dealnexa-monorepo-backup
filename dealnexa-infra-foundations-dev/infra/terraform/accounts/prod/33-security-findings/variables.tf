variable "aws_region" {
  description = "AWS region"
  type        = string
}

variable "account_id" {
  description = "AWS account ID"
  type        = string
}

variable "environment" {
  description = "Environment name (dev|prod)"
  type        = string
}

# Universal tags (required)
variable "owner" {
  description = "Team or role responsible"
  type        = string
}

variable "cost_center" {
  description = "Financial attribution"
  type        = string
}

variable "criticality" {
  description = "Business impact (low|medium|high)"
  type        = string
}

variable "repository" {
  description = "Source repository name"
  type        = string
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

# Noise filtering thresholds
variable "securityhub_severity_min" {
  description = "Minimum Security Hub severity label (LOW|MEDIUM|HIGH|CRITICAL)"
  type        = string
  default     = "HIGH"
}

variable "guardduty_severity_min" {
  description = "Minimum GuardDuty numeric severity (0-10). Typical: 4 or 5."
  type        = number
  default     = 4
}