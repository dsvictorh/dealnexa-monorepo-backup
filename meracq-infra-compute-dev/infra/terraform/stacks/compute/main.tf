locals {
  name_prefix = "${var.app_group}-${var.app_name}-${var.environment}"

  # Networking (from 20-networking remote state)
  vpc_id             = data.terraform_remote_state.networking.outputs.vpc_id
  private_subnet_ids = data.terraform_remote_state.networking.outputs.private_subnet_ids
  public_subnet_ids  = data.terraform_remote_state.networking.outputs.public_subnet_ids

  # Security groups (from 22-network-security remote state)
  sg_app_id = data.terraform_remote_state.network_security.outputs.sg_app_id

  # ECR image URLs (managed locally in ecr.tf)
  ecr_monolith_api_url = aws_ecr_repository.this["meracq-monolith-api"].repository_url
  ecr_api_gateway_url  = aws_ecr_repository.this["meracq-api-gateway"].repository_url
}
