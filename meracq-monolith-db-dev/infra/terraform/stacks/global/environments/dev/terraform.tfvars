aws_region  = "us-east-1"
environment = "dev"

app_group = "meracq"
app_name  = "meracq-monolith-db"

repository   = "meracq-monolith-db"
service_name = "meracq-monolith-db"

owner       = "platform"
cost_center = "platform"
criticality = "medium"

# Foundations remote state (dev account)
foundations_state_bucket               = "dnx-dev-tfstate-959038055737-us-east-1"
foundations_state_region               = "us-east-1"
foundations_key_prefix                 = "foundations"
foundations_network_security_state_key = "foundations/dev/22-network-security/terraform.tfstate"

# CodeStar / GitHub connection
codestar_connection_arn = "arn:aws:codestar-connections:us-east-1:959038055737:connection/3e4af6e5-9c85-4508-b967-fb6992c95e37"
gha_oidc_role_name      = "dnx-dev-gha-oidc-apps-plan"

# CodeBuild settings
db_instance_id         = "meracq-meracq-monolith-db-dev"
db_admin_secret_name   = "/dnx/dev/meracq/meracq-monolith-db/postgres/admin"
db_app_secret_name     = "/dnx/dev/meracq/meracq-monolith-db/postgres/app"
db_gateway_secret_name = "/dnx/dev/meracq/meracq-monolith-db/postgres/gateway-app"
db_migrate_env         = "development"
