aws_region   = "us-east-1"
environment  = "prod"
owner        = "platform"
cost_center  = "platform"
criticality  = "high"
repository   = "dealnexa-infra-foundations"
service_name = "networking"

vpc_name = "dnx-prod-vpc-main"
vpc_cidr = "10.20.0.0/16"

az_count = 2

public_subnet_cidrs  = ["10.20.0.0/20", "10.20.16.0/20"]
private_subnet_cidrs = ["10.20.32.0/20", "10.20.48.0/20"]

enable_nat_gateway = true
nat_gateway_per_az = true
