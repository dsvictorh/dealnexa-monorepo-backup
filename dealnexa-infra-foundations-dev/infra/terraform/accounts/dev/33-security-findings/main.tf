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
  stack_name = "33-security-findings"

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

  service_name  = "security-findings"
  stack_version = "1.0.0"
}

#
# Remote state: Stack 32 Guardrails Alerting (SNS topic)
#
data "terraform_remote_state" "guardrails" {
  backend = "s3"
  config = {
    bucket       = "dnx-dev-tfstate-959038055737-us-east-1"
    key          = "foundations/dev/32-guardrails-alerting/terraform.tfstate"
    region       = var.aws_region
    use_lockfile = true
  }
}

locals {
  alerts_sns_topic_arn  = data.terraform_remote_state.guardrails.outputs.sns_topic_arn
  alerts_sns_topic_name = data.terraform_remote_state.guardrails.outputs.sns_topic_name
}

#
# Enable Security Hub + GuardDuty
#
resource "aws_securityhub_account" "this" {}

resource "aws_guardduty_detector" "this" {
  enable = true
  tags   = local.default_tags
}

resource "aws_guardduty_detector_feature" "runtime_monitoring" {
  detector_id = aws_guardduty_detector.this.id
  name        = "RUNTIME_MONITORING"
  status      = "ENABLED"

  additional_configuration {
    name   = "ECS_FARGATE_AGENT_MANAGEMENT"
    status = "DISABLED"
  }

  additional_configuration {
    name   = "EC2_AGENT_MANAGEMENT"
    status = "DISABLED"
  }
}

resource "aws_guardduty_detector_feature" "eks_runtime_monitoring" {
  detector_id = aws_guardduty_detector.this.id
  name        = "EKS_RUNTIME_MONITORING"
  status      = "ENABLED"

  additional_configuration {
    name   = "EKS_ADDON_MANAGEMENT"
    status = "DISABLED"
  }
}

#
# Amazon Inspector v2
#
resource "aws_inspector2_enabler" "this" {
  account_ids    = [var.account_id]
  resource_types = ["ECR", "EC2", "LAMBDA", "LAMBDA_CODE"]
}

#
# SSM: block public sharing of SSM documents
#
resource "aws_ssm_service_setting" "block_public_documents" {
  setting_id    = "arn:aws:ssm:${var.aws_region}:${var.account_id}:servicesetting/ssm/documents/console/public-sharing-permission"
  setting_value = "Disable"
}

#
# EBS: block public sharing of snapshots
#
resource "aws_ebs_snapshot_block_public_access" "this" {
  state = "block-all-sharing"
}

#
# Event patterns (noise-filtered)
#
locals {
  # Security Hub: forward only >= MEDIUM and not RESOLVED
  securityhub_event_pattern = jsonencode({
    source        = ["aws.securityhub"]
    "detail-type" = ["Security Hub Findings - Imported"]
    detail = {
      findings = {
        Severity = {
          Label = ["HIGH", "CRITICAL"]
        }
        Workflow = {
          Status = [{ "anything-but" = ["RESOLVED", "SUPPRESSED"] }]
        }
        RecordState = ["ACTIVE"]
      }
    }
  })

  # GuardDuty: forward only >= guardduty_severity_min
  guardduty_event_pattern = jsonencode({
    source        = ["aws.guardduty"]
    "detail-type" = ["GuardDuty Finding"]
    detail = {
      severity = [{ "numeric" = [">=", var.guardduty_severity_min] }]
    }
  })
}

#
# Rules -> SNS (via module)
#
module "securityhub_findings_to_sns" {
  source = "../../../modules/eventbridge_to_sns_alerts"

  name          = "dnx-${var.environment}-securityhub-findings"
  description   = "Security Hub findings (>= ${var.securityhub_severity_min}) -> SNS alerts"
  event_pattern = local.securityhub_event_pattern
  sns_topic_arn = local.alerts_sns_topic_arn
  tags          = local.default_tags

  depends_on = [aws_securityhub_account.this]
}

module "guardduty_findings_to_sns" {
  source = "../../../modules/eventbridge_to_sns_alerts"

  name          = "dnx-${var.environment}-guardduty-findings"
  description   = "GuardDuty findings (severity >= ${var.guardduty_severity_min}) -> SNS alerts"
  event_pattern = local.guardduty_event_pattern
  sns_topic_arn = local.alerts_sns_topic_arn
  tags          = local.default_tags

  depends_on = [aws_guardduty_detector.this]
}

#
# SNS Topic Policy:
# - Allow EventBridge to publish, restricted by SourceAccount + SourceArn (specific rules).
# - Allow Cost Anomaly Detection (costalerts.amazonaws.com) to publish, restricted by SourceAccount
#   and SourceArn pattern for anomaly subscriptions.
#
data "aws_iam_policy_document" "sns_events_publish" {
  # 1) EventBridge -> SNS (only our two rules)
  statement {
    sid    = "AllowEventBridgePublishFromRules"
    effect = "Allow"

    principals {
      type        = "Service"
      identifiers = ["events.amazonaws.com"]
    }

    actions   = ["sns:Publish"]
    resources = [local.alerts_sns_topic_arn]

    condition {
      test     = "StringEquals"
      variable = "aws:SourceAccount"
      values   = [var.account_id]
    }

    condition {
      test     = "ArnEquals"
      variable = "aws:SourceArn"
      values = [
        module.securityhub_findings_to_sns.event_rule_arn,
        module.guardduty_findings_to_sns.event_rule_arn
      ]
    }
  }

  # 2) Cost Anomaly Detection -> SNS (support stack 35)
  statement {
    sid    = "AllowCostAlertsPublishFromAnomalySubscriptions"
    effect = "Allow"

    principals {
      type        = "Service"
      identifiers = ["costalerts.amazonaws.com"]
    }

    actions   = ["sns:Publish"]
    resources = [local.alerts_sns_topic_arn]

    condition {
      test     = "StringEquals"
      variable = "aws:SourceAccount"
      values   = [var.account_id]
    }

    # Cost Explorer ARNs typically have no region, so keep wildcard there.
    condition {
      test     = "ArnLike"
      variable = "aws:SourceArn"
      values = [
        "arn:aws:ce::*:${var.account_id}:anomalysubscription/*"
      ]
    }
  }
}

resource "aws_sns_topic_policy" "alerts" {
  arn    = local.alerts_sns_topic_arn
  policy = data.aws_iam_policy_document.sns_events_publish.json

  depends_on = [
    module.securityhub_findings_to_sns,
    module.guardduty_findings_to_sns
  ]
}