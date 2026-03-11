aws_region  = "us-east-1"
environment = "dev"
owner       = "platform"
cost_center = "platform"
criticality = "medium"

tf_state_bucket_name    = "dnx-dev-tfstate-959038055737-us-east-1"
tf_lock_table_name      = "dnx-dev-tflock-us-east-1"
tf_state_kms_alias_name = "dnx-dev-tfstate-us-east-1"

force_destroy = false
