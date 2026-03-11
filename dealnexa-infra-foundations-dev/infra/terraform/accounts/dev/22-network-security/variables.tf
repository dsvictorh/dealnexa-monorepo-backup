variable "aws_region" {
  type    = string
  default = "us-east-1"
}

variable "environment" {
  type    = string
  default = "dev"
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
  default = "medium"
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

variable "name_prefix" {
  type    = string
  default = "dnx-dev"
}

variable "kafka_port" {
  type    = number
  default = 9092
}

variable "postgres_port" {
  type    = number
  default = 5432
}
