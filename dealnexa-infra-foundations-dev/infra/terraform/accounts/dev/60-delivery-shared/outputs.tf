output "codestar_connection_arn" {
  value       = aws_codestarconnections_connection.github.arn
  description = "ARN of the CodeStar Connection to GitHub; reference in app CodeBuild projects"
}

output "codestar_connection_id" {
  value       = aws_codestarconnections_connection.github.id
  description = "ID of the CodeStar Connection"
}

output "codestar_connection_name" {
  value       = aws_codestarconnections_connection.github.name
  description = "Name of the CodeStar Connection"
}

output "codestar_connection_status" {
  value       = aws_codestarconnections_connection.github.connection_status
  description = "Connection status (PENDING/AVAILABLE); must be manually activated post-creation"
}

output "codestar_connection_user_role_arn" {
  value       = aws_iam_role.codestar_connection_user.arn
  description = "ARN of the assumable role for SSO users to access CodeStar connection"
}

output "codestar_connection_user_role_name" {
  value       = aws_iam_role.codestar_connection_user.name
  description = "Name of the assumable role for SSO users (use this in Terraform provider assume_role blocks)"
}

output "codestar_connection_use_policy_arn" {
  value       = aws_iam_policy.codestar_connection_use.arn
  description = "ARN of the IAM policy granting UseConnection permission for the CodeStar connection"
}

output "codestar_connection_use_policy_name" {
  value       = aws_iam_policy.codestar_connection_use.name
  description = "Name of the IAM policy granting UseConnection permission"
}

# ------------------------------------------------------------------------
# Automation Roles with CodeStar Connection Access
# ------------------------------------------------------------------------
# List of automation IAM roles (e.g., OIDC) granted direct access to use the connection.
# ------------------------------------------------------------------------

output "automation_roles_with_access" {
  value       = var.automation_role_names
  description = "List of automation IAM roles granted direct permission to use the CodeStar connection"
}

output "codebuild_roles_with_connection_access" {
  value       = var.codebuild_service_role_names
  description = "List of CodeBuild service roles granted UseConnection permission on this connection"
}

# ------------------------------------------------------------------------
# CodeBuild Source Credential
# ------------------------------------------------------------------------
# This account-level registration must exist before any CodeBuild project
# uses source.auth.type = CODECONNECTIONS. App stacks can reference this
# output to verify the dependency is met.
# ------------------------------------------------------------------------

output "codebuild_github_source_credential_arn" {
  value       = aws_codebuild_source_credential.github.arn
  description = "ARN of the CodeBuild source credential that registers the GitHub CodeConnections connection for this account/region"
}

output "codebuild_github_source_credential_id" {
  value       = aws_codebuild_source_credential.github.id
  description = "ID (server_type/auth_type) of the CodeBuild source credential — confirms account-level GITHUB/CODECONNECTIONS registration"
}
