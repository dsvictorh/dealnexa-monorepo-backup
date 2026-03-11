aws_region  = "us-east-1"
environment = "dev"

app_group = "meracq"
app_name  = "meracq-monolith-db"

repository   = "meracq-monolith-db"
service_name = "meracq-monolith-db"

owner       = "platform"
cost_center = "platform"
criticality = "medium"

db_name                     = "meracq"
db_admin_username           = "meracq_admin"
db_instance_class           = "db.t4g.micro"
db_allocated_storage_gb     = 20
db_max_allocated_storage_gb = 100

db_multi_az              = false
db_backup_retention_days = 7
db_deletion_protection   = false
db_apply_immediately     = true

engine_version  = "18.2"
rds_force_ssl   = 0
prevent_destroy = false

# Foundations remote state (dev account bucket + explicit keys)
foundations_state_bucket                  = "dnx-dev-tfstate-959038055737-us-east-1"
foundations_state_region                  = "us-east-1"
foundations_key_prefix                    = "foundations"
foundations_network_security_state_key    = "foundations/dev/22-network-security/terraform.tfstate"
foundations_relational_platform_state_key = "foundations/dev/40-relational-platform/terraform.tfstate"
