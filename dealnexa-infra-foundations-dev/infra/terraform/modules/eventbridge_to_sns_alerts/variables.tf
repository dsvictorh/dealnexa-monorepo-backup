variable "name" {
  description = "Base name for the EventBridge rule/target (e.g., dnx-dev-securityhub-findings)"
  type        = string
}

variable "description" {
  description = "Description for the EventBridge rule"
  type        = string
  default     = null
}

variable "event_pattern" {
  description = "EventBridge event pattern as a JSON string"
  type        = string
}

variable "sns_topic_arn" {
  description = "SNS topic ARN to publish matched events"
  type        = string
}

variable "tags" {
  description = "Tags to apply to resources that support tagging"
  type        = map(string)
  default     = {}
}