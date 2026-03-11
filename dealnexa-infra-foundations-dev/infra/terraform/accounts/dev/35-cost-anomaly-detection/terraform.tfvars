aws_region   = "us-east-1"
environment  = "dev"
account_id   = "959038055737"
repository   = "dealnexa-infra-foundations"
service_name = "cost-anomaly-detection"

# Remote state (stack 32)
guardrails_state_bucket = "dnx-dev-tfstate-959038055737-us-east-1"
guardrails_state_key    = "foundations/dev/32-guardrails-alerting/terraform.tfstate"

# Anomaly alerting threshold (USD)
anomaly_threshold_usd = 20