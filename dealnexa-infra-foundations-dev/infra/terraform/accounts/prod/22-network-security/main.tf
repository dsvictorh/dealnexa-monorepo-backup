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
  stack_name = "22-network-security"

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
}

data "terraform_remote_state" "network" {
  backend = "s3"
  config = {
    bucket = "dnx-prod-tfstate-077437902091-us-east-1"
    key    = "foundations/prod/20-networking/terraform.tfstate"
    region = "us-east-1"
  }
}

module "sg" {
  source      = "../../../modules/network_security_baseline"
  name_prefix = var.name_prefix
  vpc_id      = data.terraform_remote_state.network.outputs.vpc_id

  kafka_port    = var.kafka_port
  postgres_port = var.postgres_port
}
