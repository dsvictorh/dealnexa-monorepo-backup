aws_region  = "us-east-1"
environment = "prod"
owner       = "platform"
cost_center = "platform"
criticality = "high"

tf_state_bucket_name    = "dnx-prod-tfstate-077437902091-us-east-1"
tf_lock_table_name      = "dnx-prod-tflock-us-east-1"
tf_state_kms_alias_name = "dnx-prod-tfstate-us-east-1"

force_destroy = false
