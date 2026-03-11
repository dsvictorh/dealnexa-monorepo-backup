variable "aws_region" {
  type    = string
  default = "us-east-1"
}

variable "environment" {
  type    = string
  default = "prod"
}

variable "owner" {
  type    = string
  default = "platform"
}

variable "cost_center" {
  type    = string
  default = "platform"
}

variable "criticality" {
  type    = string
  default = "high"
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
variable "endpoints_name" {
  description = "Base name for endpoints."
  type        = string
  default     = "dnx-prod-vpce"
}
