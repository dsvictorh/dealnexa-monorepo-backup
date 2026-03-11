locals {
  codebuild_project_name = "dnx-${var.environment}-${var.app_group}-${var.service_name}-migrations"

  tags = {
    CostCenter  = var.cost_center
    Criticality = var.criticality
    Environment = var.environment
    ManagedBy   = "terraform"
    Owner       = var.owner
    Repository  = var.repository
    ServiceName = var.service_name
  }
}

resource "aws_codebuild_project" "migrations" {
  name         = local.codebuild_project_name
  description  = "Runs database migrations for ${var.github_org}/${var.repository} inside VPC"
  service_role = aws_iam_role.codebuild_migrations.arn

  build_timeout = 30

  artifacts {
    type = "NO_ARTIFACTS"
  }

  environment {
    compute_type                = var.codebuild_compute_type
    image                       = var.codebuild_image
    type                        = "LINUX_CONTAINER"
    image_pull_credentials_type = "CODEBUILD"

    environment_variable {
      name  = "AWS_REGION"
      value = var.aws_region
    }

    environment_variable {
      name  = "DB_INSTANCE_ID"
      value = var.db_instance_id
    }

    environment_variable {
      name  = "DB_SECRET_NAME"
      value = var.db_admin_secret_name
    }

    environment_variable {
      name  = "DB_MIGRATE_ENV"
      value = var.db_migrate_env
    }

    environment_variable {
      name  = "DB_APP_SECRET_NAME"
      value = var.db_app_secret_name
    }

    environment_variable {
      name  = "DB_GATEWAY_SECRET_NAME"
      value = var.db_gateway_secret_name
    }
  }

  source {
    type                = "GITHUB"
    location            = "https://github.com/${var.github_org}/${var.repository}.git"
    git_clone_depth     = 1
    buildspec           = "infra/codebuild/buildspec.migrations.yml"
    report_build_status = true
  }

  vpc_config {
    vpc_id             = data.terraform_remote_state.networking.outputs.vpc_id
    subnets            = data.terraform_remote_state.networking.outputs.private_subnet_ids
    security_group_ids = [data.terraform_remote_state.network_security.outputs.sg_app_id]
  }

  logs_config {
    cloudwatch_logs {
      group_name  = aws_cloudwatch_log_group.codebuild_migrations.name
      stream_name = "migrations"
    }
  }

  depends_on = [
    aws_iam_role_policy.gha_oidc_codestar,
    aws_iam_role_policy.codebuild_migrations_inline,
  ]

  tags = merge(
    local.tags,
    { Name = local.codebuild_project_name }
  )
}