variable "aws_region" {
  description = "AWS region to deploy foundational resources."
  type        = string
  default     = "us-east-1"
}

variable "environment" {
  description = "Environment name used for tagging."
  type        = string
  default     = "dev"
}

variable "owner" {
  description = "Owner tag value (team or role)."
  type        = string
  default     = "platform"
}

variable "cost_center" {
  description = "CostCenter tag value."
  type        = string
  default     = "platform"
}

variable "criticality" {
  description = "Criticality tag value."
  type        = string
  default     = "medium"
}

variable "tf_state_bucket_name" {
  description = "S3 bucket name for Terraform remote state."
  type        = string
}

variable "tf_lock_table_name" {
  description = "DynamoDB table name for Terraform state locking."
  type        = string
}

variable "tf_state_kms_alias_name" {
  description = "KMS alias name (without 'alias/' prefix) for state encryption."
  type        = string
}

variable "force_destroy" {
  description = "If true, allows deletion of the state bucket even if it contains objects. Use with caution."
  type        = bool
  default     = false
}
