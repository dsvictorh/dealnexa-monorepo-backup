aws_region  = "us-east-1"
environment = "dev"
account_id  = "959038055737"

# Mandatory tags
owner        = "PlatformEngineering"
cost_center  = "DealNexa"
criticality  = "medium"
repository   = "deal-nexa-foundations"
service_name = "foundations"

# ECR baseline set (minimal, future-proof)
# Add more only when there's a clear shared-platform rationale.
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

# Lifecycle hygiene defaults
untagged_expire_days            = 14
tag_prefix_to_retain            = "release-"
keep_last_images_per_tag_prefix = 50

additional_tags = {}