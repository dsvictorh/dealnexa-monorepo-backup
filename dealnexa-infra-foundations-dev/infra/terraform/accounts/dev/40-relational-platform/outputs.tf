output "relational_kms_key_arn" {
  value = aws_kms_key.relational.arn
}

output "db_subnet_group_name" {
  value = aws_db_subnet_group.relational.name
}

output "db_security_group_id" {
  value = data.terraform_remote_state.network_security.outputs.sg_rds_id
}