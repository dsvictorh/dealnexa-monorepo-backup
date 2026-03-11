data "terraform_remote_state" "networking" {
  backend = "s3"
  config = {
    bucket = var.foundations_state_bucket
    key    = var.foundations_networking_state_key
    region = var.aws_region
  }
}

data "terraform_remote_state" "network_security" {
  backend = "s3"
  config = {
    bucket = var.foundations_state_bucket
    key    = var.foundations_network_security_state_key
    region = var.aws_region
  }
}
