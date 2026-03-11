locals {
  oidc_url = "https://token.actions.githubusercontent.com"

  # Branch patterns per environment
  branch_patterns = var.is_prod ? var.prod_branch_patterns : var.dev_branch_patterns

  # Convert (repo, branch) into GitHub OIDC "sub" patterns:
  # repo:<org>/<repo>:ref:refs/heads/<branch>
  # Also include environment-based subs for jobs that use `environment:` in the workflow
  # (GitHub replaces the ref sub with repo:<org>/<repo>:environment:<name> in that case).
  foundations_subs = concat(
    [
      for b in local.branch_patterns :
      "repo:${var.github_org}/${var.foundations_repo}:ref:refs/heads/${b}"
    ],
    [
      for e in var.foundations_apply_environments :
      "repo:${var.github_org}/${var.foundations_repo}:environment:${e}"
    ]
  )

  apps_subs = var.apps_allow_all_org_repos ? [
    "repo:${var.github_org}/*:ref:refs/heads/*"
    ] : flatten([
      for r in var.apps_repos : [
        for b in local.branch_patterns :
        "repo:${var.github_org}/${r}:ref:refs/heads/${b}"
      ]
  ])

  # PLAN subs (PRs). GitHub's sub for pull_request is commonly:
  # - repo:ORG/REPO:pull_request
  # Some older examples / tooling may surface PR merge refs, so we support both patterns.
  foundations_plan_subs = [
    "repo:${var.github_org}/${var.foundations_repo}:pull_request",
    "repo:${var.github_org}/${var.foundations_repo}:ref:refs/pull/*/merge",
  ]

  apps_plan_subs = var.apps_allow_all_org_repos ? [
    "repo:${var.github_org}/*:pull_request",
    "repo:${var.github_org}/*:ref:refs/pull/*/merge",
    ] : flatten([
      for r in var.apps_repos : [
        "repo:${var.github_org}/${r}:pull_request",
        "repo:${var.github_org}/${r}:ref:refs/pull/*/merge",
      ]
  ])

  # Workflow ref hardening for PLAN roles
  plan_workflow_files = var.is_prod ? var.plan_workflow_files_prod : var.plan_workflow_files_dev

  foundations_plan_workflow_refs = [
    for wf in local.plan_workflow_files :
    "${var.github_org}/${var.foundations_repo}/.github/workflows/${wf}@*"
  ]

  create_foundations_plan = length(trimspace(var.role_name_foundations_plan)) > 0
  create_apps_plan        = length(trimspace(var.role_name_apps_plan)) > 0

  # IAM resource ARNs allowed for apps IAM operations (scoped by prefix)
  allowed_role_arns = [
    for p in var.iam_role_prefixes_allowed :
    "arn:aws:iam::${var.aws_account_id}:role/${p}*"
  ]

  allowed_policy_arns = [
    for p in var.iam_role_prefixes_allowed :
    "arn:aws:iam::${var.aws_account_id}:policy/${p}*"
  ]

  # CodeBuild trigger role
  create_codebuild_trigger = length(trimspace(var.role_name_codebuild_trigger)) > 0

  # Branch patterns for CodeBuild trigger role
  codebuild_trigger_branches = length(var.codebuild_trigger_branch_patterns) > 0 ? var.codebuild_trigger_branch_patterns : local.branch_patterns

  # Trust policy subs for CodeBuild trigger role
  # DEV: dev, release/**, workflow_dispatch
  # PROD: master only
  codebuild_trigger_subs = var.is_prod ? [
    # PROD: master branch only
    "repo:${var.github_org}/*:ref:refs/heads/master"
    ] : [
    # DEV: dev, release/** branches, and workflow_dispatch
    "repo:${var.github_org}/*:ref:refs/heads/dev",
    "repo:${var.github_org}/*:ref:refs/heads/release/*",
  ]
}

# --- GitHub OIDC Provider ---
resource "aws_iam_openid_connect_provider" "github" {
  url = local.oidc_url

  client_id_list = [
    "sts.amazonaws.com"
  ]

  # GitHub Actions OIDC thumbprint.
  # If AWS ever rejects this, the fix is to update the thumbprint to the current GitHub cert chain.
  thumbprint_list = [
    "6938fd4d98bab03faadb97b34396831e3780aea1"
  ]
}

# --- Trust policies (APPLY roles) ---
data "aws_iam_policy_document" "assume_role_foundations" {
  statement {
    effect  = "Allow"
    actions = ["sts:AssumeRoleWithWebIdentity"]

    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }

    condition {
      test     = "StringEquals"
      variable = "token.actions.githubusercontent.com:aud"
      values   = ["sts.amazonaws.com"]
    }

    # APPLY is branch-bound (no PR)
    condition {
      test     = "StringLike"
      variable = "token.actions.githubusercontent.com:sub"
      values   = local.foundations_subs
    }
  }
}

data "aws_iam_policy_document" "assume_role_apps" {
  statement {
    effect  = "Allow"
    actions = ["sts:AssumeRoleWithWebIdentity"]

    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }

    condition {
      test     = "StringEquals"
      variable = "token.actions.githubusercontent.com:aud"
      values   = ["sts.amazonaws.com"]
    }

    # APPLY is branch-bound (no PR)
    condition {
      test     = "StringLike"
      variable = "token.actions.githubusercontent.com:sub"
      values   = local.apps_subs
    }
  }
}

# --- Trust policies (PLAN roles) ---
# PLAN must work on pull_request, but still be tightly scoped:
# - repo is restricted via `sub`
# - (recommended) workflow file is restricted via `job_workflow_ref`
data "aws_iam_policy_document" "assume_role_foundations_plan" {
  count = local.create_foundations_plan ? 1 : 0

  statement {
    effect  = "Allow"
    actions = ["sts:AssumeRoleWithWebIdentity"]

    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }

    condition {
      test     = "StringEquals"
      variable = "token.actions.githubusercontent.com:aud"
      values   = ["sts.amazonaws.com"]
    }

    # Allow PR plans and (optionally) branch-based plans.
    condition {
      test     = "StringLike"
      variable = "token.actions.githubusercontent.com:sub"
      values   = concat(local.foundations_plan_subs, local.foundations_subs)
    }

    dynamic "condition" {
      for_each = var.enforce_job_workflow_ref ? [1] : []
      content {
        test     = "StringLike"
        variable = "token.actions.githubusercontent.com:job_workflow_ref"
        values   = local.foundations_plan_workflow_refs
      }
    }
  }
}

data "aws_iam_policy_document" "assume_role_apps_plan" {
  count = local.create_apps_plan ? 1 : 0

  statement {
    effect  = "Allow"
    actions = ["sts:AssumeRoleWithWebIdentity"]

    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }

    condition {
      test     = "StringEquals"
      variable = "token.actions.githubusercontent.com:aud"
      values   = ["sts.amazonaws.com"]
    }

    condition {
      test     = "StringLike"
      variable = "token.actions.githubusercontent.com:sub"
      values   = concat(local.apps_plan_subs, local.apps_subs)
    }
  }
}

# --- Trust policy for CodeBuild trigger role ---
data "aws_iam_policy_document" "assume_role_codebuild_trigger" {
  count = local.create_codebuild_trigger ? 1 : 0

  statement {
    effect  = "Allow"
    actions = ["sts:AssumeRoleWithWebIdentity"]

    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }

    condition {
      test     = "StringEquals"
      variable = "token.actions.githubusercontent.com:aud"
      values   = ["sts.amazonaws.com"]
    }

    # Allow specific branches and workflow_dispatch
    condition {
      test     = "StringLike"
      variable = "token.actions.githubusercontent.com:sub"
      values   = local.codebuild_trigger_subs
    }
  }
}

# --- Roles (APPLY) ---
resource "aws_iam_role" "foundations" {
  name               = var.role_name_foundations
  assume_role_policy = data.aws_iam_policy_document.assume_role_foundations.json
}

resource "aws_iam_role" "apps" {
  name               = var.role_name_apps
  assume_role_policy = data.aws_iam_policy_document.assume_role_apps.json
}

# --- Roles (PLAN) ---
resource "aws_iam_role" "foundations_plan" {
  count              = local.create_foundations_plan ? 1 : 0
  name               = var.role_name_foundations_plan
  assume_role_policy = data.aws_iam_policy_document.assume_role_foundations_plan[0].json
}

resource "aws_iam_role" "apps_plan" {
  count              = local.create_apps_plan ? 1 : 0
  name               = var.role_name_apps_plan
  assume_role_policy = data.aws_iam_policy_document.assume_role_apps_plan[0].json
}

# --- CodeBuild trigger role ---
resource "aws_iam_role" "codebuild_trigger" {
  count              = local.create_codebuild_trigger ? 1 : 0
  name               = var.role_name_codebuild_trigger
  assume_role_policy = data.aws_iam_policy_document.assume_role_codebuild_trigger[0].json

  tags = {
    Name        = var.role_name_codebuild_trigger
    Description = "GitHub OIDC role for triggering CodeBuild projects"
  }
}

# --- Attach managed policies (practical v1) ---
resource "aws_iam_role_policy_attachment" "foundations_admin" {
  count      = var.attach_admin_to_foundations ? 1 : 0
  role       = aws_iam_role.foundations.name
  policy_arn = "arn:aws:iam::aws:policy/AdministratorAccess"
}

resource "aws_iam_role_policy_attachment" "foundations_plan_admin" {
  count      = var.attach_admin_to_foundations && local.create_foundations_plan ? 1 : 0
  role       = aws_iam_role.foundations_plan[0].name
  policy_arn = "arn:aws:iam::aws:policy/AdministratorAccess"
}

resource "aws_iam_role_policy_attachment" "apps_poweruser" {
  count      = var.attach_poweruser_to_apps ? 1 : 0
  role       = aws_iam_role.apps.name
  policy_arn = "arn:aws:iam::aws:policy/PowerUserAccess"
}

resource "aws_iam_role_policy_attachment" "apps_plan_poweruser" {
  count      = var.attach_poweruser_to_apps && local.create_apps_plan ? 1 : 0
  role       = aws_iam_role.apps_plan[0].name
  policy_arn = "arn:aws:iam::aws:policy/PowerUserAccess"
}

# --- Add minimal IAM permissions for apps roles (so Terraform can manage app roles/policies) ---
# PowerUserAccess does not grant broad IAM write, so we add scoped IAM write for selected prefixes.
data "aws_iam_policy_document" "apps_iam_scoped" {
  statement {
    sid    = "ScopedIamRoleAndPolicyManagement"
    effect = "Allow"
    actions = [
      "iam:CreateRole",
      "iam:DeleteRole",
      "iam:GetRole",
      "iam:UpdateRole",
      "iam:TagRole",
      "iam:UntagRole",

      "iam:AttachRolePolicy",
      "iam:DetachRolePolicy",
      "iam:PutRolePolicy",
      "iam:DeleteRolePolicy",
      "iam:GetRolePolicy",
      "iam:ListAttachedRolePolicies",
      "iam:ListRolePolicies",

      "iam:CreatePolicy",
      "iam:DeletePolicy",
      "iam:GetPolicy",
      "iam:GetPolicyVersion",
      "iam:CreatePolicyVersion",
      "iam:DeletePolicyVersion",
      "iam:SetDefaultPolicyVersion",
      "iam:ListPolicyVersions",
      "iam:TagPolicy",
      "iam:UntagPolicy",

      "iam:PassRole"
    ]

    resources = concat(local.allowed_role_arns, local.allowed_policy_arns)
  }

  statement {
    sid    = "CodeBuildManagement"
    effect = "Allow"
    actions = [
      "codebuild:CreateProject",
      "codebuild:UpdateProject",
      "codebuild:DeleteProject",
      "codebuild:BatchGetProjects",
      "codebuild:ListProjects",
      "codebuild:StartBuild",
      "codebuild:BatchGetBuilds",
      "codebuild:StopBuild"
    ]

    resources = [
      "arn:aws:codebuild:*:${var.aws_account_id}:project/dnx-*"
    ]
  }

  statement {
    sid    = "CodeStarConnectionsForCodeBuild"
    effect = "Allow"
    actions = [
      # Legacy prefix — connection ARNs still use arn:aws:codestar-connections:...
      "codestar-connections:UseConnection",
      "codestar-connections:GetConnection",
      # New codeconnections prefix — AWS is migrating IAM action namespace; include both
      "codeconnections:UseConnection",
      "codeconnections:GetConnectionToken",
    ]

    resources = [
      "arn:aws:codestar-connections:*:${var.aws_account_id}:connection/*"
    ]
  }
}

resource "aws_iam_role_policy" "apps_iam_scoped" {
  name   = "apps-iam-scoped"
  role   = aws_iam_role.apps.id
  policy = data.aws_iam_policy_document.apps_iam_scoped.json
}

resource "aws_iam_role_policy" "apps_plan_iam_scoped" {
  count  = local.create_apps_plan ? 1 : 0
  name   = "apps-iam-scoped"
  role   = aws_iam_role.apps_plan[0].id
  policy = data.aws_iam_policy_document.apps_iam_scoped.json
}

# --- CodeBuild trigger role permissions (least privilege) ---
data "aws_iam_policy_document" "codebuild_trigger_permissions" {
  count = local.create_codebuild_trigger ? 1 : 0

  statement {
    sid    = "CodeBuildTriggerOnly"
    effect = "Allow"
    actions = [
      "codebuild:StartBuild",
      "codebuild:BatchGetBuilds"
    ]

    # Scope to only dnx-* CodeBuild projects in this account/region
    resources = [
      "arn:aws:codebuild:*:${var.aws_account_id}:project/dnx-*"
    ]
  }
}

resource "aws_iam_role_policy" "codebuild_trigger_permissions" {
  count  = local.create_codebuild_trigger ? 1 : 0
  name   = "codebuild-trigger-permissions"
  role   = aws_iam_role.codebuild_trigger[0].id
  policy = data.aws_iam_policy_document.codebuild_trigger_permissions[0].json
}
