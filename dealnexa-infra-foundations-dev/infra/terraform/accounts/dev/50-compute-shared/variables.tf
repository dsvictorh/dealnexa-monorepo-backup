variable "aws_region" {
  description = "AWS region for the stack."
  type        = string
  default     = "us-east-1"
}

variable "environment" {
  description = "Environment name (dev/prod)."
  type        = string
}

variable "account_id" {
  description = "AWS Account ID (used for documentation/consistency; backend is hardcoded)."
  type        = string
}

# Mandatory tags (baseline)
variable "owner" {
  description = "Tag: Owner"
  type        = string
}

variable "cost_center" {
  description = "Tag: CostCenter"
  type        = string
}

variable "criticality" {
  description = "Tag: Criticality (e.g., low/medium/high)."
  type        = string
}

variable "repository" {
  description = "Tag: Repository (the repo managing this stack)."
  type        = string
}

variable "service_name" {
  description = "Tag: ServiceName (platform/service identifier)."
  type        = string
}

variable "additional_tags" {
  description = "Optional additional tags to merge into default_tags."
  type        = map(string)
  default     = {}
}

# ECR baseline
variable "ecr_repositories" {
  description = <<EOT
Map of ECR repositories to create. Keys are suffixes; a stable 'dnx-<env>-' prefix is applied.
Example key: 'shared-base' -> repo name becomes 'dnx-dev-shared-base'
EOT

  type = map(object({
    image_tag_mutability = string # MUTABLE or IMMUTABLE
    scan_on_push         = bool
  }))
}

# Lifecycle defaults (hygiene)
variable "untagged_expire_days" {
  description = "Expire untagged images older than this many days."
  type        = number
  default     = 14
}

variable "tag_prefix_to_retain" {
  description = "Tag prefix list used for retention rule (single prefix for simplicity)."
  type        = string
  default     = "release-"
}

variable "keep_last_images_per_tag_prefix" {
  description = "Keep last N images for the configured tag prefix."
  type        = number
  default     = 50
}