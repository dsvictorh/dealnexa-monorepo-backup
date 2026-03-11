aws_region  = "us-east-1"
environment = "prod"

app_group = "meracq"
app_name  = "compute"

repository   = "meracq-infra-compute"
service_name = "meracq-infra-compute"

owner       = "platform"
cost_center = "platform"
criticality = "high"

# JWT (Auth0 prod tenant — set before deploying prod)
jwt_issuer   = "SET_ON_DEPLOY"
jwt_audience = "SET_ON_DEPLOY"

# CORS
cors_origins = "SET_ON_DEPLOY"

# Database (fill in from meracq-monolith-db outputs after DB stack is applied)
db_address = "meracq-meracq-monolith-db-prod.ckru6ao8ae6q.us-east-1.rds.amazonaws.com"
db_name    = "meracq"

# Kafka (fill in after Kafka EC2 is deployed)
kafka_bootstrap_servers = ""

# ECS sizing (prod)
monolith_api_cpu    = 512
monolith_api_memory = 1024
api_gateway_cpu     = 512
api_gateway_memory  = 1024

monolith_api_desired_count = 2
api_gateway_desired_count  = 2

log_retention_days = 30

# ECR
ecr_keep_last_images = 100

# Foundations remote state (prod account)
foundations_state_bucket               = "dnx-prod-tfstate-077437902091-us-east-1"
foundations_state_region               = "us-east-1"
foundations_key_prefix                 = "foundations"
foundations_networking_state_key       = "foundations/prod/20-networking/terraform.tfstate"
foundations_network_security_state_key = "foundations/prod/22-network-security/terraform.tfstate"
