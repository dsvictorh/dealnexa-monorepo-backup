aws_region   = "us-east-1"
environment  = "prod"
account_id   = "077437902091"
repository   = "dealnexa-infra-foundations"
service_name = "cost-anomaly-detection"

# Remote state (stack 32)
guardrails_state_bucket = "dnx-prod-tfstate-077437902091-us-east-1"
guardrails_state_key    = "foundations/prod/32-guardrails-alerting/terraform.tfstate"

# Anomaly alerting threshold (USD)
anomaly_threshold_usd = 50