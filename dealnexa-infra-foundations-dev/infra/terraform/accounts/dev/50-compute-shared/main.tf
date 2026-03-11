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
  stack_name = "50-compute-shared"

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

  # Enforce a consistent naming baseline in the account.
  # Each repo key is a suffix; we apply a stable "dnx-<env>-" prefix.
  repo_name_map = {
    for suffix, cfg in var.ecr_repositories :
    suffix => {
      name                 = "dnx-${var.environment}-${suffix}"
      image_tag_mutability = cfg.image_tag_mutability
      scan_on_push         = cfg.scan_on_push
    }
  }

  # Standard lifecycle policy:
  # - expire untagged images older than N days
  # - keep last N images per tag prefix (e.g. "release-", "main-", "sha-")
  # This is meant to be "safe default hygiene", not an app policy.
  lifecycle_policy = jsonencode({
    rules = [
      {
        rulePriority = 1
        description  = "Expire untagged images older than ${var.untagged_expire_days} days"
        selection = {
          tagStatus   = "untagged"
          countType   = "sinceImagePushed"
          countUnit   = "days"
          countNumber = var.untagged_expire_days
        }
        action = { type = "expire" }
      },
      {
        rulePriority = 10
        description  = "Keep last ${var.keep_last_images_per_tag_prefix} images for tag prefix ${var.tag_prefix_to_retain}"
        selection = {
          tagStatus     = "tagged"
          tagPrefixList = [var.tag_prefix_to_retain]
          countType     = "imageCountMoreThan"
          countNumber   = var.keep_last_images_per_tag_prefix
        }
        action = { type = "expire" }
      }
    ]
  })
}

resource "aws_ecr_repository" "this" {
  for_each = local.repo_name_map

  name                 = each.value.name
  image_tag_mutability = each.value.image_tag_mutability

  image_scanning_configuration {
    scan_on_push = each.value.scan_on_push
  }
}

resource "aws_ecr_lifecycle_policy" "this" {
  for_each = aws_ecr_repository.this

  repository = each.value.name
  policy     = local.lifecycle_policy
}
