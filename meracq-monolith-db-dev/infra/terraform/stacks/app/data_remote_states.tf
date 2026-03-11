data "terraform_remote_state" "network_security" {
  backend = "s3"
  config = {
    bucket = var.foundations_state_bucket
    key    = var.foundations_network_security_state_key
    region = var.aws_region
  }
}

data "terraform_remote_state" "relational_platform" {
  backend = "s3"
  config = {
    bucket = var.foundations_state_bucket
    key    = var.foundations_relational_platform_state_key
    region = var.aws_region
  }
}

data "terraform_remote_state" "delivery_shared" {
  backend = "s3"
  config = {
    bucket = var.foundations_state_bucket
    key    = "${var.foundations_key_prefix}/${var.environment}/60-delivery-shared/terraform.tfstate"
    region = var.aws_region
  }
}

# Resolve KMS key by alias (alias/dnx-<env>-relational).
data "aws_kms_alias" "relational" {
  name = local.relational_kms_alias
}