provider "aws" {
  region = var.aws_region

  default_tags {
    tags = {
      CostCenter  = var.cost_center
      Criticality = var.criticality
      Environment = var.environment
      ManagedBy   = "terraform"
      Owner       = var.owner
    }
  }
}
