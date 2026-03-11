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
  stack_name = "60-delivery-shared"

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

# ------------------------------------------------------------------------
# CodeStar Connection to GitHub
# ------------------------------------------------------------------------
# Establishes AWS ↔ GitHub integration for CI/CD tooling.
# Applications reference this connection ARN when configuring CodeBuild/CodePipeline.
# Manual activation required post-creation via AWS Console.
# ------------------------------------------------------------------------

resource "aws_codestarconnections_connection" "github" {
  name          = var.connection_name
  provider_type = "GitHub"

  tags = {
    Name = var.connection_name
  }
}

# ------------------------------------------------------------------------
# IAM Policy for CodeStar/CodeConnections Access
# ------------------------------------------------------------------------
# Grants UseConnection permission for automation roles and CodeBuild service roles.
# Both codestar-connections:* (legacy ARN prefix) and codeconnections:* (new API prefix)
# actions are included because AWS enforces whichever naming it resolves against —
# the ARN format (arn:aws:codestar-connections:...) is fixed but the IAM action
# namespace is gradually migrating to codeconnections:*.
# ------------------------------------------------------------------------

resource "aws_iam_policy" "codestar_connection_use" {
  name        = "${var.connection_name}-use"
  description = "Allows using the ${var.connection_name} CodeStar/CodeConnections connection for CodeBuild projects"
  path        = "/"

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Sid    = "AllowUseCodeStarConnection"
        Effect = "Allow"
        Action = [
          # Legacy codestar-connections prefix (connection ARN uses arn:aws:codestar-connections:...)
          "codestar-connections:UseConnection",
          # New codeconnections prefix — AWS is migrating; both are evaluated in practice
          "codeconnections:UseConnection",
          "codeconnections:GetConnectionToken",
        ]
        Resource = aws_codestarconnections_connection.github.arn
      }
    ]
  })

  tags = {
    Name = "${var.connection_name}-use"
  }
}

# ------------------------------------------------------------------------
# Attach CodeStar Connection Policy to Automation Roles (Direct)
# ------------------------------------------------------------------------
# Provides automation OIDC roles with direct permission to use the connection.
# Note: SSO roles cannot be attached directly (AWS-managed and protected).
# SSO users will use the assumable role below instead.
# ------------------------------------------------------------------------

resource "aws_iam_role_policy_attachment" "codestar_connection_access" {
  for_each = toset(var.automation_role_names)

  role       = each.value
  policy_arn = aws_iam_policy.codestar_connection_use.arn
}

# ------------------------------------------------------------------------
# Attach CodeStar Connection Policy to CodeBuild Service Roles
# ------------------------------------------------------------------------
# AWS requires the CodeBuild service_role itself to have UseConnection on the
# connection ARN — in addition to the caller that registers the project.
# App repos define CodeBuild service roles; their names are listed here so
# Foundations can attach the least-privilege connection policy.
# See: https://docs.aws.amazon.com/dtconsole/latest/userguide/security-iam.html
# ------------------------------------------------------------------------

resource "aws_iam_role_policy_attachment" "codebuild_connection_access" {
  for_each = toset(var.codebuild_service_role_names)

  role       = each.value
  policy_arn = aws_iam_policy.codestar_connection_use.arn
}

# ------------------------------------------------------------------------
# Assumable Role for SSO Users
# ------------------------------------------------------------------------
# AWS-managed SSO roles cannot have policies attached directly (protected).
# This assumable role allows any SSO admin/poweruser to assume it via wildcard trust policy.
# Terraform configurations will need to assume this role when creating CodeBuild projects.
# ------------------------------------------------------------------------

resource "aws_iam_role" "codestar_connection_user" {
  name        = "${var.connection_name}-user"
  description = "Assumable role for using ${var.connection_name} - allows SSO admin users to access CodeStar connection"

  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Effect = "Allow"
        Principal = {
          AWS = "arn:aws:iam::${data.aws_caller_identity.current.account_id}:root"
        }
        Action = "sts:AssumeRole"
        Condition = {
          StringLike = {
            "aws:PrincipalArn" = [
              "arn:aws:iam::${data.aws_caller_identity.current.account_id}:role/aws-reserved/sso.amazonaws.com/*/AWSReservedSSO_AWSAdministratorAccess_*",
              "arn:aws:iam::${data.aws_caller_identity.current.account_id}:role/aws-reserved/sso.amazonaws.com/*/AWSReservedSSO_AWSPowerUserAccess_*",
              "arn:aws:iam::${data.aws_caller_identity.current.account_id}:role/${var.environment}-gha-oidc-*"
            ]
          }
        }
      }
    ]
  })

  tags = {
    Name = "${var.connection_name}-user"
  }
}

# Attach policy to assumable role
resource "aws_iam_role_policy_attachment" "codestar_connection_user" {
  role       = aws_iam_role.codestar_connection_user.name
  policy_arn = aws_iam_policy.codestar_connection_use.arn
}

# ------------------------------------------------------------------------
# Register CodeConnections Connection as a CodeBuild Source Credential
# ------------------------------------------------------------------------
# AWS CodeBuild requires an account-level source credential registration
# (ImportSourceCredentials) before any project can use CODECONNECTIONS auth.
# Only ONE credential per region / server_type / auth_type is kept; all
# CodeBuild projects in this account that source from GitHub via
# CodeConnections will share this registration.
#
# Without this resource, aws_codebuild_project.* with
# source.auth.type = CODECONNECTIONS will fail at CreateProject time with:
#   OAuthProviderException: User is not authorized to access connection <ARN>
#
# The foundations-apply role (AdministratorAccess) must run this deploy
# BEFORE any app stack creates a CodeBuild project against this connection.
# ------------------------------------------------------------------------

resource "aws_codebuild_source_credential" "github" {
  auth_type   = "CODECONNECTIONS"
  server_type = "GITHUB"
  token       = aws_codestarconnections_connection.github.arn
}

# Data source for current account ID
data "aws_caller_identity" "current" {}
