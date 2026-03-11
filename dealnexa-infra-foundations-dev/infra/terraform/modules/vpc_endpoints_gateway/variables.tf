variable "vpc_id" {
  description = "Target VPC ID."
  type        = string
}

variable "aws_region" {
  description = "AWS region (used to build service names)."
  type        = string
}

variable "route_table_ids" {
  description = "Route table IDs to associate with the gateway endpoints (typically private RTs)."
  type        = list(string)
}

variable "name" {
  description = "Base name for endpoint resources."
  type        = string
}
