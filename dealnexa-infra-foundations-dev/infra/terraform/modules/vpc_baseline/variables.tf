variable "name" {
  description = "Base name for VPC resources (e.g., dnx-dev-vpc-main)."
  type        = string
}

variable "vpc_cidr" {
  description = "CIDR block for the VPC (e.g., 10.10.0.0/16)."
  type        = string
}

variable "az_count" {
  description = "How many Availability Zones to use (recommended: 2)."
  type        = number
  default     = 2
  validation {
    condition     = var.az_count >= 2 && var.az_count <= 3
    error_message = "az_count must be 2 or 3."
  }
}

variable "public_subnet_cidrs" {
  description = "List of CIDRs for public subnets, length must match az_count."
  type        = list(string)
}

variable "private_subnet_cidrs" {
  description = "List of CIDRs for private subnets, length must match az_count."
  type        = list(string)
}

variable "enable_nat_gateway" {
  description = "Whether to create NAT gateway(s) for private subnets."
  type        = bool
  default     = true
}

variable "nat_gateway_per_az" {
  description = "If true, creates 1 NAT per AZ. If false, creates a single NAT in the first public subnet."
  type        = bool
  default     = false
}

variable "enable_dns_hostnames" {
  description = "Enable DNS hostnames in the VPC."
  type        = bool
  default     = true
}

variable "enable_dns_support" {
  description = "Enable DNS support in the VPC."
  type        = bool
  default     = true
}
