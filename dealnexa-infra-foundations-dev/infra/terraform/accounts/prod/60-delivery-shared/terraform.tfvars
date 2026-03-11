aws_region   = "us-east-1"
environment  = "prod"
owner        = "platform"
cost_center  = "platform"
criticality  = "high"
repository   = "dealnexa-infra-foundations"
service_name = "delivery-shared"

connection_name = "dnx-prod-github-connection"

# GitHub OIDC roles for CI/CD automation - these get direct policy attachment
# Note: SSO roles cannot be listed here (AWS-managed and protected)
# SSO users will use assumable role: dnx-prod-github-connection-user
automation_role_names = [
  "dnx-prod-gha-oidc-foundations-apply",
  "dnx-prod-gha-oidc-foundations-plan",
  "dnx-prod-gha-oidc-apps-apply",
  "dnx-prod-gha-oidc-apps-plan", # PLAN role runs terraform apply for app stacks (creates CodeBuild projects)
]

# CodeBuild service roles that need UseConnection on this connection.
# AWS requires the CB service_role itself to have UseConnection at build time,
# independently of the caller that created the project.
codebuild_service_role_names = [
  # Add prod CodeBuild service role names here when app stacks are deployed to prod
  # e.g. "dnx-prod-meracq-meracq-monolith-db-codebuild-migrations",
]
