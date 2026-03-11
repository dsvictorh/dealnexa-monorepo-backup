############################
# ECR Repositories
#
# Manages ECR repos for all Meracq services.
# Naming convention: dnx-{environment}-{suffix}
# Dev images are MUTABLE (dev-latest overwrites on each push).
# Prod images are IMMUTABLE (release tags cannot be overwritten).
############################

locals {
  ecr_repos = toset([
    "meracq-monolith-api",
    "meracq-api-gateway",
    "meracq-auth",
    "meracq-payment",
  ])

  ecr_image_tag_mutability = var.environment == "prod" ? "IMMUTABLE" : "MUTABLE"

  ecr_lifecycle_policy = jsonencode({
    rules = [
      {
        rulePriority = 1
        description  = "Expire untagged images older than 14 days"
        selection = {
          tagStatus   = "untagged"
          countType   = "sinceImagePushed"
          countUnit   = "days"
          countNumber = 14
        }
        action = { type = "expire" }
      },
      {
        rulePriority = 10
        description  = "Keep last ${var.ecr_keep_last_images} images for tag prefix release-"
        selection = {
          tagStatus     = "tagged"
          tagPrefixList = ["release-"]
          countType     = "imageCountMoreThan"
          countNumber   = var.ecr_keep_last_images
        }
        action = { type = "expire" }
      }
    ]
  })
}

resource "aws_ecr_repository" "this" {
  for_each = local.ecr_repos

  name                 = "dnx-${var.environment}-${each.key}"
  image_tag_mutability = local.ecr_image_tag_mutability

  image_scanning_configuration {
    scan_on_push = true
  }
}

resource "aws_ecr_lifecycle_policy" "this" {
  for_each = aws_ecr_repository.this

  repository = each.value.name
  policy     = local.ecr_lifecycle_policy
}
