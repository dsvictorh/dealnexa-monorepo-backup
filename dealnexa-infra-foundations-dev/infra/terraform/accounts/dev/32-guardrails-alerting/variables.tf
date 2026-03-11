variable "aws_region" {
  description = "AWS region for this stack."
  type        = string
}

variable "environment" {
  description = "Deployment environment (dev|prod)."
  type        = string
}

variable "account_id" {
  description = "AWS Account ID where this stack is deployed."
  type        = string
}

variable "slack_team_id" {
  description = "Slack workspace (team) ID for AWS Chatbot (e.g. T01XXXXXXX). Workspace must be authorized in AWS Chatbot console first."
  type        = string
}

variable "slack_channel_id" {
  description = "Slack channel ID for AWS Chatbot alerts (e.g. C01XXXXXXX)."
  type        = string
}

# Tagging standard inputs
variable "owner" {
  description = "Team or role responsible (tag: Owner)."
  type        = string
}

variable "cost_center" {
  description = "Financial attribution (tag: CostCenter)."
  type        = string
}

variable "criticality" {
  description = "Business impact (tag: Criticality)."
  type        = string
}

variable "repository" {
  description = "Source repository name (tag: Repository)."
  type        = string
  default     = "dealnexa-infra-foundations"
}

variable "service_name" {
  description = "Name of the service (tag: ServiceName)."
  type        = string
  default     = "security"
}

variable "additional_tags" {
  type        = map(string)
  default     = {}
  description = "Additional tags to merge with defaults"
}