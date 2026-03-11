aws_region  = "us-east-1"
environment = "prod"
account_id  = "077437902091"

# Mandatory tags
owner        = "PlatformEngineering"
cost_center  = "DealNexa"
criticality  = "high"
repository   = "deal-nexa-foundations"
service_name = "foundations"

ecr_repositories = {
  "shared-base" = {
    image_tag_mutability = "IMMUTABLE"
    scan_on_push         = true
  }
  "shared-tools" = {
    image_tag_mutability = "IMMUTABLE"
    scan_on_push         = true
  }
}

untagged_expire_days            = 14
tag_prefix_to_retain            = "release-"
keep_last_images_per_tag_prefix = 100

additional_tags = {}