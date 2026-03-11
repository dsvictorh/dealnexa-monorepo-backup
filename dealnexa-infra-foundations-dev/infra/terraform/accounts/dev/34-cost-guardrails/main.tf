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
  stack_name = "34-cost-guardrails"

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

data "terraform_remote_state" "guardrails" {
  backend = "s3"
  config = {
    bucket  = var.guardrails_state_bucket
    key     = var.guardrails_state_key
    region  = var.aws_region
    encrypt = true
  }
}

locals {
  sns_topic_arn = try(data.terraform_remote_state.guardrails.outputs.sns_topic_arn, null)

  budget_name = "dnx-${var.environment}-monthly-cost-budget"
}

resource "aws_budgets_budget" "monthly_cost" {
  name         = local.budget_name
  budget_type  = "COST"
  time_unit    = "MONTHLY"
  limit_amount = tostring(var.monthly_budget_amount_usd)
  limit_unit   = "USD"

  # Optional but useful (keeps it aligned with how AWS shows actual spend)
  cost_types {
    include_credit             = true
    include_discount           = true
    include_other_subscription = true
    include_recurring          = true
    include_refund             = true
    include_subscription       = true
    include_support            = true
    include_tax                = true
    include_upfront            = true
    use_amortized              = false
    use_blended                = false
  }

  dynamic "notification" {
    for_each = var.budget_alert_thresholds
    content {
      comparison_operator = "GREATER_THAN"
      threshold           = notification.value
      threshold_type      = "PERCENTAGE"
      notification_type   = "ACTUAL"

      # Reuse SNS topic from stack 32 (guardrails-alerting)
      subscriber_sns_topic_arns = local.sns_topic_arn != null ? [local.sns_topic_arn] : []
    }
  }

  tags = local.default_tags
}