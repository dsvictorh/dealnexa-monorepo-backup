variable "aws_region" {
  description = "AWS region where resources will be created."
  type        = string
  default     = "us-east-1"
}

variable "environment" {
  description = "Environment name (dev/prod)."
  type        = string
}

variable "account_id" {
  description = "AWS account id (used for conventions/consistency; may also be useful for future policy conditions)."
  type        = string
}

variable "repository" {
  description = "Repository name for standard tagging."
  type        = string
}

variable "owner" {
  description = "Owner tag value."
  type        = string
  default     = "platform"
}

variable "cost_center" {
  description = "CostCenter tag value."
  type        = string
  default     = "platform"
}

variable "criticality" {
  description = "Criticality tag value (low/medium/high)."
  type        = string
  default     = "low"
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

variable "guardrails_state_bucket" {
  description = "S3 bucket for remote state of stack 32 (guardrails-alerting)."
  type        = string
}

variable "guardrails_state_key" {
  description = "S3 key for remote state of stack 32 (guardrails-alerting)."
  type        = string
}

variable "anomaly_threshold_usd" {
  description = "Absolute USD impact threshold for anomaly alerts."
  type        = number
}