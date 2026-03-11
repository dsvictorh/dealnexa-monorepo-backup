module "backend_state" {
  source = "../../../modules/backend_state"

  bucket_name         = var.tf_state_bucket_name
  dynamodb_table_name = var.tf_lock_table_name
  kms_alias_name      = var.tf_state_kms_alias_name
  force_destroy       = var.force_destroy
}
