variable "aws_region" {
  type = string
}

variable "account_id" {
  type = string
}

variable "environment" {
  type = string
}

variable "owner" {
  type = string
}

variable "cost_center" {
  type = string
}

variable "criticality" {
  type = string
}

variable "repository" {
  type = string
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