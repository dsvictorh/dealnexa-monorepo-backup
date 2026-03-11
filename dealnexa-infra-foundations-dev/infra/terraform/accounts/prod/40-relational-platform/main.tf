terraform {
  required_version = ">= 1.14.0"

  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = ">= 6.34"
    }
  }
}

provider "aws" {
  region = var.aws_region

  default_tags {
    tags = local.default_tags
  }
}

locals {
  stack_name = "40-relational-platform"

  # Mandatory tagging baseline.
  # No "Version" tag in foundations stacks; these are primitives, not app releases.
  default_tags = merge(
    {
      CostCenter  = var.cost_center
      Criticality = var.criticality
      Environment = var.environment
      ManagedBy   = "terraform"
      Owner       = var.owner
      Repository  = var.repository
      ServiceName = var.service_name
      Stack       = local.stack_name
    },
    var.additional_tags
  )

  service_name  = "relational-platform"
  stack_version = "1.0.0"
}

#
# Remote state: Networking (private subnets)
#
data "terraform_remote_state" "networking" {
  backend = "s3"
  config = {
    bucket       = "dnx-prod-tfstate-077437902091-us-east-1"
    key          = "foundations/prod/20-networking/terraform.tfstate"
    region       = var.aws_region
    use_lockfile = true
  }
}

#
# Remote state: Network Security (sg_rds_id)
#
data "terraform_remote_state" "network_security" {
  backend = "s3"
  config = {
    bucket       = "dnx-prod-tfstate-077437902091-us-east-1"
    key          = "foundations/prod/22-network-security/terraform.tfstate"
    region       = var.aws_region
    use_lockfile = true
  }
}

#
# KMS Key for relational workloads
#
resource "aws_kms_key" "relational" {
  description             = "KMS key for relational database workloads (${var.environment})"
  enable_key_rotation     = true
  deletion_window_in_days = 30

  tags = local.default_tags
}

resource "aws_kms_alias" "relational" {
  name          = "alias/dnx-${var.environment}-relational"
  target_key_id = aws_kms_key.relational.key_id
}

#
# DB Subnet Group (private subnets)
#
resource "aws_db_subnet_group" "relational" {
  name       = "dnx-${var.environment}-db-subnets"
  subnet_ids = data.terraform_remote_state.networking.outputs.private_subnet_ids

  tags = local.default_tags
}