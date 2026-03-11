# Parameter group (Postgres 14 family) with rds.force_ssl toggle (currently 0 per request)
resource "aws_db_parameter_group" "postgres" {
  name        = "${local.name_prefix}-pg"
  family      = "postgres${tonumber(split(".", var.engine_version)[0])}"
  description = "Parameter group for ${local.name_prefix}"

  parameter {
    name  = "rds.force_ssl"
    value = tostring(var.rds_force_ssl)
  }
}

resource "aws_db_instance" "postgres_protected" {
  count = var.prevent_destroy ? 1 : 0

  identifier = local.name_prefix

  engine         = "postgres"
  engine_version = var.engine_version

  db_name  = var.db_name
  username = var.db_admin_username
  password = jsondecode(data.aws_secretsmanager_secret_version.db_admin_current.secret_string).password
  port     = var.db_port

  instance_class        = var.db_instance_class
  allocated_storage     = var.db_allocated_storage_gb
  max_allocated_storage = var.db_max_allocated_storage_gb
  storage_encrypted     = true
  kms_key_id            = data.aws_kms_alias.relational.target_key_arn

  multi_az                = var.db_multi_az
  backup_retention_period = var.db_backup_retention_days

  deletion_protection = var.db_deletion_protection
  apply_immediately   = var.db_apply_immediately

  publicly_accessible = var.db_publicly_accessible

  db_subnet_group_name   = data.terraform_remote_state.relational_platform.outputs.db_subnet_group_name
  vpc_security_group_ids = [data.terraform_remote_state.network_security.outputs.sg_rds_id]

  parameter_group_name = aws_db_parameter_group.postgres.name

  auto_minor_version_upgrade      = true
  enabled_cloudwatch_logs_exports = ["postgresql"]

  # If decide to configure these later, keep them as vars; for now, let AWS choose.
  # maintenance_window = null
  # backup_window      = null

  lifecycle {
    prevent_destroy = true
  }
}

resource "aws_db_instance" "postgres_unprotected" {
  count = var.prevent_destroy ? 0 : 1

  identifier = local.name_prefix

  engine         = "postgres"
  engine_version = var.engine_version

  db_name  = var.db_name
  username = var.db_admin_username
  password = jsondecode(data.aws_secretsmanager_secret_version.db_admin_current.secret_string).password
  port     = var.db_port

  instance_class        = var.db_instance_class
  allocated_storage     = var.db_allocated_storage_gb
  max_allocated_storage = var.db_max_allocated_storage_gb
  storage_encrypted     = true
  kms_key_id            = data.aws_kms_alias.relational.target_key_arn

  multi_az                = var.db_multi_az
  backup_retention_period = var.db_backup_retention_days

  deletion_protection = var.db_deletion_protection
  apply_immediately   = var.db_apply_immediately

  publicly_accessible = var.db_publicly_accessible

  db_subnet_group_name   = data.terraform_remote_state.relational_platform.outputs.db_subnet_group_name
  vpc_security_group_ids = [data.terraform_remote_state.network_security.outputs.sg_rds_id]

  parameter_group_name = aws_db_parameter_group.postgres.name

  auto_minor_version_upgrade      = true
  enabled_cloudwatch_logs_exports = ["postgresql"]

  lifecycle {
    prevent_destroy = false
  }
}
