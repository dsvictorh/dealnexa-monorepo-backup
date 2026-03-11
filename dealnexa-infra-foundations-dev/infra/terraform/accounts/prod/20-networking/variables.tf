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

variable "vpc_name" {
  type = string
}

variable "vpc_cidr" {
  type = string
}

variable "az_count" {
  type    = number
  default = 2
}

variable "public_subnet_cidrs" {
  type = list(string)
}

variable "private_subnet_cidrs" {
  type = list(string)
}

variable "enable_nat_gateway" {
  type    = bool
  default = true
}

variable "nat_gateway_per_az" {
  type    = bool
  default = false
}
