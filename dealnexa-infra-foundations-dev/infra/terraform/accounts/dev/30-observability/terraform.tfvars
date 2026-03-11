aws_region     = "us-east-1"
account_id     = "959038055737"
environment    = "dev"
retention_days = 30

# Remote state for 20-networking (dev)
network_state_bucket     = "dnx-dev-tfstate-959038055737-us-east-1"
network_state_lock_table = "dnx-dev-tflock-us-east-1"
network_state_key        = "accounts/dev/20-networking/terraform.tfstate"

owner        = "platform"
cost_center  = "platform"
criticality  = "low"
repository   = "dealnexa-infra-foundations"
service_name = "observability"
