data "aws_secretsmanager_secret" "db_admin" {
  name = var.db_admin_secret_name
}

# Looked up by name so this stack does not own the secret — it lives in the app stack.
# count = 0 when db_app_secret_name is not yet set (app stack not deployed yet).
data "aws_secretsmanager_secret" "db_app_user" {
  count = var.db_app_secret_name != "" ? 1 : 0
  name  = var.db_app_secret_name
}

# Looked up by name so this stack does not own the secret — it lives in the app stack.
# count = 0 when db_gateway_secret_name is not yet set (app stack not deployed yet).
data "aws_secretsmanager_secret" "db_gateway_user" {
  count = var.db_gateway_secret_name != "" ? 1 : 0
  name  = var.db_gateway_secret_name
}

# The GHA OIDC role that runs this stack needs codestar-connections:UseConnection
# in order for Terraform to create a CodeBuild project that references the connection.
# We grant it here via an inline policy so it is in place before the project is created.
data "aws_iam_role" "gha_oidc" {
  name = var.gha_oidc_role_name
}

resource "aws_iam_role_policy" "gha_oidc_codestar" {
  name = "codestar-use-connection-${var.app_group}-${var.service_name}"
  role = data.aws_iam_role.gha_oidc.id

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Sid      = "UseCodeStarConnection"
      Effect   = "Allow"
      Action   = "codestar-connections:UseConnection"
      Resource = var.codestar_connection_arn
    }]
  })
}

data "aws_iam_policy_document" "codebuild_assume_role" {
  statement {
    effect = "Allow"
    principals {
      type        = "Service"
      identifiers = ["codebuild.amazonaws.com"]
    }
    actions = ["sts:AssumeRole"]
  }
}

resource "aws_iam_role" "codebuild_migrations" {
  name               = "dnx-${var.environment}-${var.app_group}-${var.service_name}-codebuild-migrations"
  assume_role_policy = data.aws_iam_policy_document.codebuild_assume_role.json
  tags               = local.tags
}

data "aws_iam_policy_document" "codebuild_migrations_policy" {
  statement {
    sid    = "CloudWatchLogs"
    effect = "Allow"
    actions = [
      "logs:CreateLogStream",
      "logs:PutLogEvents"
    ]
    resources = [
      "${aws_cloudwatch_log_group.codebuild_migrations.arn}:*"
    ]
  }

  statement {
    sid    = "CloudWatchLogsCreateGroup"
    effect = "Allow"
    actions = [
      "logs:CreateLogGroup"
    ]
    resources = ["*"]
  }

  statement {
    sid    = "ReadDbAdminSecret"
    effect = "Allow"
    actions = [
      "secretsmanager:GetSecretValue",
      "secretsmanager:DescribeSecret"
    ]
    resources = [data.aws_secretsmanager_secret.db_admin.arn]
  }

  dynamic "statement" {
    for_each = var.db_app_secret_name != "" ? [1] : []
    content {
      sid    = "ReadDbAppSecret"
      effect = "Allow"
      actions = [
        "secretsmanager:GetSecretValue",
        "secretsmanager:DescribeSecret"
      ]
      resources = [data.aws_secretsmanager_secret.db_app_user[0].arn]
    }
  }

  dynamic "statement" {
    for_each = var.db_gateway_secret_name != "" ? [1] : []
    content {
      sid    = "ReadDbGatewaySecret"
      effect = "Allow"
      actions = [
        "secretsmanager:GetSecretValue",
        "secretsmanager:DescribeSecret"
      ]
      resources = [data.aws_secretsmanager_secret.db_gateway_user[0].arn]
    }
  }

  statement {
    sid    = "DescribeRds"
    effect = "Allow"
    actions = [
      "rds:DescribeDBInstances"
    ]
    resources = ["*"]
  }

  statement {
    sid    = "VpcNetworkInterfaces"
    effect = "Allow"
    actions = [
      "ec2:CreateNetworkInterface",
      "ec2:DeleteNetworkInterface",
      "ec2:DescribeDhcpOptions",
      "ec2:DescribeNetworkInterfaces",
      "ec2:DescribeSecurityGroups",
      "ec2:DescribeSubnets",
      "ec2:DescribeVpcs",
    ]
    resources = ["*"]
  }

  statement {
    sid    = "CreateNetworkInterfacePermission"
    effect = "Allow"
    actions = [
      "ec2:CreateNetworkInterfacePermission",
    ]
    resources = [
      "arn:aws:ec2:${var.aws_region}:${data.aws_caller_identity.current.account_id}:network-interface/*",
    ]
    condition {
      test     = "StringEquals"
      variable = "ec2:AuthorizedService"
      values   = ["codebuild.amazonaws.com"]
    }
  }

  statement {
    sid    = "UseCodeStarConnection"
    effect = "Allow"
    actions = [
      "codestar-connections:UseConnection"
    ]
    resources = [
      var.codestar_connection_arn
    ]
  }
}

resource "aws_iam_role_policy" "codebuild_migrations_inline" {
  role   = aws_iam_role.codebuild_migrations.id
  policy = data.aws_iam_policy_document.codebuild_migrations_policy.json
}