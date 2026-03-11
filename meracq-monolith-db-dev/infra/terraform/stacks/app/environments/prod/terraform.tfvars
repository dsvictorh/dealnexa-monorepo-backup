aws_region  = "us-east-1"
environment = "prod"

app_group = "meracq"
app_name  = "meracq-monolith-db"

repository   = "meracq-monolith-db"
service_name = "meracq-monolith-db"

owner       = "platform"
cost_center = "platform"
criticality = "high"

db_name                     = "meracq"
db_admin_username           = "meracq_admin"
db_instance_class           = "db.t4g.small"
db_allocated_storage_gb     = 50
db_max_allocated_storage_gb = 200

db_multi_az              = true
db_backup_retention_days = 14
db_deletion_protection   = true
db_apply_immediately     = false

engine_version  = "18.2"
rds_force_ssl   = 0
prevent_destroy = true

# Foundations remote state (prod account bucket + explicit keys)
foundations_state_bucket                  = "dnx-prod-tfstate-077437902091-us-east-1"
foundations_state_region                  = "us-east-1"
foundations_key_prefix                    = "foundations"
foundations_network_security_state_key    = "foundations/prod/22-network-security/terraform.tfstate"
foundations_relational_platform_state_key = "foundations/prod/40-relational-platform/terraform.tfstate"
