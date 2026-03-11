variable "name_prefix" {
  description = "Prefix for resource names, e.g. dnx-dev"
  type        = string
}

variable "vpc_id" {
  description = "VPC ID where security groups will be created."
  type        = string
}

variable "kafka_port" {
  description = "Kafka broker port."
  type        = number
  default     = 9092
}

variable "postgres_port" {
  description = "PostgreSQL port."
  type        = number
  default     = 5432
}
