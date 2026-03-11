terraform {
  backend "s3" {
    bucket         = "dnx-prod-tfstate-077437902091-us-east-1"
    key            = "foundations/prod/40-relational-platform/terraform.tfstate"
    region         = "us-east-1"
    dynamodb_table = "dnx-prod-tflock-us-east-1"
    encrypt        = true
  }
}