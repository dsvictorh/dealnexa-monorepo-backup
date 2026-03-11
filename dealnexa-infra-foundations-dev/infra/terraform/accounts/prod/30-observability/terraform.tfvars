aws_region     = "us-east-1"
account_id     = "077437902091"
environment    = "prod"
retention_days = 90

# Remote state for 20-networking (prod)
network_state_bucket     = "dnx-prod-tfstate-077437902091-us-east-1"
network_state_lock_table = "dnx-prod-tflock-us-east-1"
network_state_key        = "accounts/prod/20-networking/terraform.tfstate"

owner        = "platform"
cost_center  = "platform"
criticality  = "low"
repository   = "dealnexa-infra-foundations"
service_name = "observability"
