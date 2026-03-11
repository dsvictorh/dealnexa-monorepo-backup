variable "aws_region" {
  description = "AWS region for the stack."
  type        = string
  default     = "us-east-1"
}

variable "environment" {
  description = "Environment name (dev/prod)."
  type        = string
}

variable "account_id" {
  description = "AWS Account ID."
  type        = string
}

variable "repository" {
  description = "Repository name for tagging."
  type        = string
  default     = "dealnexa-infra-foundations"
}

variable "cost_center" {
  description = "Cost center tag."
  type        = string
  default     = "platform"
}

variable "owner" {
  description = "Owner tag."
  type        = string
  default     = "platform"
}

variable "criticality" {
  description = "Criticality tag."
  type        = string
  default     = "low"
}

variable "service_name" {
  description = "ServiceName tag."
  type        = string
  default     = "cost-guardrails"
}

variable "additional_tags" {
  type        = map(string)
  default     = {}
  description = "Additional tags to merge with defaults"
}

variable "monthly_budget_amount_usd" {
  description = "Monthly cost budget in USD."
  type        = number
}

variable "budget_alert_thresholds" {
  description = "Threshold percentages for budget notifications (e.g., [80, 100])."
  type        = list(number)
  default     = [80, 100]
}

variable "guardrails_state_bucket" {
  description = "S3 bucket that stores the remote state for 32-guardrails-alerting."
  type        = string
}

variable "guardrails_state_key" {
  description = "State key for 32-guardrails-alerting."
  type        = string
}