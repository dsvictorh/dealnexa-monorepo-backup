terraform {
  backend "s3" {
    bucket         = "dnx-dev-tfstate-959038055737-us-east-1"
    key            = "foundations/dev/40-relational-platform/terraform.tfstate"
    region         = "us-east-1"
    dynamodb_table = "dnx-dev-tflock-us-east-1"
    encrypt        = true
  }
}