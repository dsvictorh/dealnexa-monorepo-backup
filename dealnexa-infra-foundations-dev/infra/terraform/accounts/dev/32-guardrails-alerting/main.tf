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
  stack_name = "32-guardrails-alerting"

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

  sns_topic_name = "dnx-${var.environment}-guardrails-alerts"
  rule_name      = "dnx-${var.environment}-guardrails-config-compliance"
}

resource "aws_sns_topic" "guardrails_alerts" {
  name = local.sns_topic_name
}

# EventBridge rule: Control Tower guardrails are implemented with AWS Config rules in member accounts.
# So we alert on Config compliance changes and evaluation results.
resource "aws_cloudwatch_event_rule" "config_compliance" {
  name        = local.rule_name
  description = "Alerts on AWS Config compliance changes and evaluation results (useful for Control Tower guardrails)."

  event_pattern = jsonencode({
    source        = ["aws.config"]
    "detail-type" = ["Config Rules Compliance Change"]
    detail = {
      newEvaluationResult = {
        complianceType = ["NON_COMPLIANT"]
      }
    }
  })
}

resource "aws_cloudwatch_event_target" "to_sns" {
  rule      = aws_cloudwatch_event_rule.config_compliance.name
  target_id = "sns-guardrails-alerts"
  arn       = aws_sns_topic.guardrails_alerts.arn
}

data "aws_iam_policy_document" "sns_topic_policy" {
  statement {
    sid     = "AllowEventBridgePublish"
    effect  = "Allow"
    actions = ["sns:Publish"]

    principals {
      type        = "Service"
      identifiers = ["events.amazonaws.com"]
    }

    resources = [aws_sns_topic.guardrails_alerts.arn]

    condition {
      test     = "ArnEquals"
      variable = "aws:SourceArn"
      values   = [aws_cloudwatch_event_rule.config_compliance.arn]
    }
  }
}

resource "aws_sns_topic_policy" "allow_eventbridge" {
  arn    = aws_sns_topic.guardrails_alerts.arn
  policy = data.aws_iam_policy_document.sns_topic_policy.json
}

resource "aws_iam_role" "chatbot" {
  name = "dnx-${var.environment}-chatbot-slack-alerts"

  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect    = "Allow"
      Principal = { Service = "chatbot.amazonaws.com" }
      Action    = "sts:AssumeRole"
    }]
  })
}

resource "aws_iam_role_policy_attachment" "chatbot" {
  role       = aws_iam_role.chatbot.name
  policy_arn = "arn:aws:iam::aws:policy/CloudWatchReadOnlyAccess"
}

resource "aws_chatbot_slack_channel_configuration" "alerts" {
  configuration_name = "dnx-${var.environment}-infra-alerts"
  slack_team_id      = var.slack_team_id
  slack_channel_id   = var.slack_channel_id
  iam_role_arn       = aws_iam_role.chatbot.arn
  sns_topic_arns     = [aws_sns_topic.guardrails_alerts.arn]
  logging_level      = "ERROR"
  tags               = local.default_tags
}