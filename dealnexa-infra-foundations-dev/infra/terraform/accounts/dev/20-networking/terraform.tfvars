aws_region   = "us-east-1"
environment  = "dev"
owner        = "platform"
cost_center  = "platform"
criticality  = "medium"
repository   = "dealnexa-infra-foundations"
service_name = "networking"

vpc_name = "dnx-dev-vpc-main"
vpc_cidr = "10.10.0.0/16"

az_count = 2

public_subnet_cidrs  = ["10.10.0.0/20", "10.10.16.0/20"]
private_subnet_cidrs = ["10.10.32.0/20", "10.10.48.0/20"]

enable_nat_gateway = true
nat_gateway_per_az = false
