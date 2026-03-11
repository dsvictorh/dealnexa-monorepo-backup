aws_region  = "us-east-1"
environment = "prod"

app_group = "meracq"
app_name  = "meracq-monolith-db"

repository   = "meracq-monolith-db"
service_name = "meracq-monolith-db"

owner       = "platform"
cost_center = "platform"
criticality = "high"

# Foundations remote state (prod account)
foundations_state_bucket               = "dnx-prod-tfstate-077437902091-us-east-1"
foundations_state_region               = "us-east-1"
foundations_key_prefix                 = "foundations"
foundations_network_security_state_key = "foundations/prod/22-network-security/terraform.tfstate"

# CodeStar / GitHub connection
codestar_connection_arn = "arn:aws:codestar-connections:us-east-1:077437902091:connection/4f8d6404-2f6f-45bf-85b8-ddb00805859e"
gha_oidc_role_name      = "dnx-prod-gha-oidc-apps-plan"

# CodeBuild settings
db_instance_id         = "meracq-meracq-monolith-db-prod"
db_admin_secret_name   = "/dnx/prod/meracq/meracq-monolith-db/postgres/admin"
db_app_secret_name     = "/dnx/prod/meracq/meracq-monolith-db/postgres/app"
db_gateway_secret_name = "/dnx/prod/meracq/meracq-monolith-db/postgres/gateway-app"
db_migrate_env         = "production"
