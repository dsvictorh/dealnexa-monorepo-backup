output "tf_state_bucket_name" {
  value = module.backend_state.bucket_name
}

output "tf_lock_table_name" {
  value = module.backend_state.dynamodb_table_name
}

output "tf_state_kms_key_arn" {
  value = module.backend_state.kms_key_arn
}
