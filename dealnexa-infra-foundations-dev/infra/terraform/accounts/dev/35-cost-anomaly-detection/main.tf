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
  stack_name = "35-cost-anomaly-detection"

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

  service_name  = "cost-anomaly-detection"
  stack_version = "1.0.0"
}

#
# Remote state: Stack 32 Guardrails Alerting (SNS topic)
#
data "terraform_remote_state" "guardrails" {
  backend = "s3"
  config = {
    bucket       = var.guardrails_state_bucket
    key          = var.guardrails_state_key
    region       = var.aws_region
    use_lockfile = true
  }
}

locals {
  alerts_sns_topic_arn = data.terraform_remote_state.guardrails.outputs.sns_topic_arn
}

#
# Cost Anomaly Monitor (DIMENSIONAL by SERVICE)
#
resource "aws_ce_anomaly_monitor" "this" {
  name              = "dnx-${var.environment}-cost-anomaly-monitor"
  monitor_type      = "DIMENSIONAL"
  monitor_dimension = "SERVICE"

  tags = local.default_tags
}

#
# Anomaly Subscription -> SNS
#
resource "aws_ce_anomaly_subscription" "this" {
  name      = "dnx-${var.environment}-cost-anomaly-subscription"
  frequency = "IMMEDIATE"

  monitor_arn_list = [aws_ce_anomaly_monitor.this.arn]

  # NOTE: Cost Explorer API requires the threshold value to be a string, even though it's a numeric value. See:
  # https://docs.aws.amazon.com/aws-cost-management/latest/APIReference/API_ce_CreateAnomalySubscription.html#API_ce_CreateAnomalySubscription_RequestParameters
  threshold_expression {
    dimension {
      key           = "ANOMALY_TOTAL_IMPACT_ABSOLUTE"
      values        = [tostring(var.anomaly_threshold_usd)]
      match_options = ["GREATER_THAN_OR_EQUAL"]
    }
  }

  subscriber {
    type    = "SNS"
    address = local.alerts_sns_topic_arn
  }

  tags = local.default_tags
}