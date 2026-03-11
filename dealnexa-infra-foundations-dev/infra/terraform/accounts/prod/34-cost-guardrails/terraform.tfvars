aws_region   = "us-east-1"
environment  = "prod"
account_id   = "077437902091"
repository   = "dealnexa-infra-foundations"
service_name = "cost-guardrails"

monthly_budget_amount_usd = 300
budget_alert_thresholds   = [80, 100]

# Remote state (32-guardrails-alerting) to reuse the SNS topic
guardrails_state_bucket = "dnx-prod-tfstate-077437902091-us-east-1"
guardrails_state_key    = "foundations/prod/32-guardrails-alerting/terraform.tfstate"