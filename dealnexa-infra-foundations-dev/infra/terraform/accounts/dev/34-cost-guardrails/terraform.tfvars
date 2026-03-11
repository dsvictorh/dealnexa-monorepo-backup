aws_region   = "us-east-1"
environment  = "dev"
account_id   = "959038055737"
repository   = "dealnexa-infra-foundations"
service_name = "cost-guardrails"

monthly_budget_amount_usd = 100
budget_alert_thresholds   = [80, 100]

# Remote state (32-guardrails-alerting) to reuse the SNS topic
guardrails_state_bucket = "dnx-dev-tfstate-959038055737-us-east-1"
guardrails_state_key    = "foundations/dev/32-guardrails-alerting/terraform.tfstate"