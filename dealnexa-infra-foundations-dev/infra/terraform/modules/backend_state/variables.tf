variable "bucket_name" {
  description = "Name of the S3 bucket to store Terraform state."
  type        = string
}

variable "dynamodb_table_name" {
  description = "Name of the DynamoDB table for Terraform state locking."
  type        = string
}

variable "kms_alias_name" {
  description = "KMS alias name (without 'alias/' prefix) for state encryption."
  type        = string
}

variable "force_destroy" {
  description = "If true, allows Terraform to delete the bucket even if it contains objects. Use with extreme caution."
  type        = bool
  default     = false
}
