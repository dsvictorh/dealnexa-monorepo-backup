locals {
  name_prefix = "${var.app_group}-${var.app_name}-${var.environment}"

  # KMS alias is a *contract* defined by foundations baseline:
  # alias/dnx-<env>-relational
  relational_kms_alias = "alias/dnx-${var.environment}-relational"

  db_instance = try(
    aws_db_instance.postgres_protected[0],
    aws_db_instance.postgres_unprotected[0]
  )
}
