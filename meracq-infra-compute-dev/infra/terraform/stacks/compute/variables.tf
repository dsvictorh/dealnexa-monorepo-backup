variable "aws_region" {
  type        = string
  description = "AWS region."
  default     = "us-east-1"
}

variable "environment" {
  type        = string
  description = "Environment name. Expected: dev | prod"
}

variable "repository" {
  type        = string
  description = "GitHub repository name (for tagging)."
  default     = "meracq-infra-compute"
}

variable "service_name" {
  type        = string
  description = "Service name used for tagging and naming."
  default     = "meracq-infra-compute"
}

variable "owner" {
  type        = string
  description = "Tag Owner."
  default     = "platform"
}

variable "cost_center" {
  type        = string
  description = "Tag CostCenter."
  default     = "platform"
}

variable "criticality" {
  type        = string
  description = "Tag Criticality. dev=medium, prod=high (recommended)."
}

# App identifiers (for naming + state key convention)
variable "app_group" {
  type        = string
  description = "Main app name / app-group. Example: meracq"
}

variable "app_name" {
  type        = string
  description = "Short app name used in resource naming. Example: compute"
}

# Foundations remote state
variable "foundations_state_bucket" {
  type        = string
  description = "S3 bucket where foundations states live (per env/account)."
}

variable "foundations_state_region" {
  type        = string
  description = "Region of the foundations state bucket."
  default     = "us-east-1"
}

variable "foundations_key_prefix" {
  type        = string
  description = "Prefix for foundations state keys."
  default     = "foundations"
}

variable "foundations_networking_state_key" {
  type        = string
  description = "Key for 20-networking stack state."
}

variable "foundations_network_security_state_key" {
  type        = string
  description = "Key for 22-network-security stack state."
}

# Database (filled from meracq-monolith-db outputs after DB stack is applied)
variable "db_address" {
  type        = string
  description = "RDS hostname (from meracq-monolith-db outputs)."
}

variable "db_name" {
  type        = string
  description = "Database name."
  default     = "meracq"
}

variable "db_port" {
  type        = number
  description = "PostgreSQL port."
  default     = 5432
}

# Application config
variable "jwt_issuer" {
  type        = string
  description = "JWT issuer URL (Auth0)."
}

variable "jwt_audience" {
  type        = string
  description = "JWT audience."
}

variable "cors_origins" {
  type        = string
  description = "Comma-separated CORS allowed origins."
}

# Kafka (Step C — leave empty until broker is deployed)
variable "kafka_bootstrap_servers" {
  type        = string
  description = "Kafka bootstrap server address. Leave empty until Kafka is deployed."
  default     = ""
}

# Container ports
variable "monolith_api_port" {
  type        = number
  description = "Container port for meracq-monolith-api."
  default     = 8081
}

variable "api_gateway_port" {
  type        = number
  description = "Container port for meracq-api-gateway."
  default     = 8080
}

# Image tags (updated by CI/CD; Terraform manages infrastructure only)
variable "monolith_api_image_tag" {
  type        = string
  description = "Image tag for meracq-monolith-api ECR image."
  default     = "latest"
}

variable "api_gateway_image_tag" {
  type        = string
  description = "Image tag for meracq-api-gateway ECR image."
  default     = "latest"
}

# ECS task sizing
variable "monolith_api_cpu" {
  type        = number
  description = "CPU units for monolith-api task (256 = 0.25 vCPU)."
  default     = 256
}

variable "monolith_api_memory" {
  type        = number
  description = "Memory in MB for monolith-api task."
  default     = 512
}

variable "api_gateway_cpu" {
  type        = number
  description = "CPU units for api-gateway task."
  default     = 256
}

variable "api_gateway_memory" {
  type        = number
  description = "Memory in MB for api-gateway task."
  default     = 512
}

# ECR
variable "ecr_keep_last_images" {
  type        = number
  description = "Number of tagged release images to retain per repo."
  default     = 50
}

# ECS service desired counts
variable "monolith_api_desired_count" {
  type        = number
  description = "Desired running task count for monolith-api."
  default     = 1
}

variable "api_gateway_desired_count" {
  type        = number
  description = "Desired running task count for api-gateway."
  default     = 1
}

# ALB
variable "alb_internal" {
  type        = bool
  description = "Whether the ALB is internal (true) or internet-facing (false)."
  default     = false
}

# Logging
variable "log_retention_days" {
  type        = number
  description = "CloudWatch log retention in days."
  default     = 30
}
