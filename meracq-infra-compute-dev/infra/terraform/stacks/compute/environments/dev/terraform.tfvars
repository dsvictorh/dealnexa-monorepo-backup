aws_region  = "us-east-1"
environment = "dev"

app_group = "meracq"
app_name  = "compute"

repository   = "meracq-infra-compute"
service_name = "meracq-infra-compute"

owner       = "platform"
cost_center = "platform"
criticality = "medium"

# JWT (Auth0 dev tenant)
jwt_issuer   = "https://dev-dealnexa.us.auth0.com/"
jwt_audience = "https://meracq/"

# CORS
cors_origins = "http://localhost:4200"

# Database (fill in from meracq-monolith-db outputs after DB stack is applied)
db_address = "meracq-meracq-monolith-db-dev.cyfeec2msja9.us-east-1.rds.amazonaws.com"
db_name    = "meracq"

# Kafka (fill in after Step C — Kafka EC2 is deployed)
kafka_bootstrap_servers = ""

# ECS sizing (dev — minimal)
monolith_api_cpu    = 256
monolith_api_memory = 512
api_gateway_cpu     = 256
api_gateway_memory  = 512

monolith_api_desired_count = 1
api_gateway_desired_count  = 1

log_retention_days = 14

# ECR
ecr_keep_last_images = 50

# Foundations remote state (dev account)
foundations_state_bucket               = "dnx-dev-tfstate-959038055737-us-east-1"
foundations_state_region               = "us-east-1"
foundations_key_prefix                 = "foundations"
foundations_networking_state_key       = "foundations/dev/20-networking/terraform.tfstate"
foundations_network_security_state_key = "foundations/dev/22-network-security/terraform.tfstate"
