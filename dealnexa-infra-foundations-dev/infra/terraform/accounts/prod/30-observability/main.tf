terraform {
  required_version = ">= 1.14.0"

  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = ">= 6.34"
    }
  }
}

provider "aws" {
  region = var.aws_region

  default_tags {
    tags = local.default_tags
  }
}

locals {
  stack_name = "30-observability"

  # Mandatory tagging baseline.
  # No "Version" tag in foundations stacks; these are primitives, not app releases.
  default_tags = merge(
    {
      CostCenter  = var.cost_center
      Criticality = var.criticality
      Environment = var.environment
      ManagedBy   = "terraform"
      Owner       = var.owner
      Repository  = var.repository
      ServiceName = var.service_name
      Stack       = local.stack_name
    },
    var.additional_tags
  )

  name_prefix = "dnx-${var.environment}"

  # S3 bucket names must be globally unique and lowercase.
  flowlogs_bucket_name = lower("${local.name_prefix}-vpcflowlogs-${var.account_id}-${var.aws_region}")

  # We keep flow logs under a predictable prefix for easier lifecycle + analytics later.
  flowlogs_prefix = "AWSLogs/${var.account_id}/vpcflowlogs/${var.aws_region}/"
}

data "terraform_remote_state" "network" {
  backend = "s3"
  config = {
    bucket = "dnx-prod-tfstate-077437902091-us-east-1"
    key    = "foundations/prod/20-networking/terraform.tfstate"
    region = "us-east-1"
  }
}

# --- S3 bucket to store VPC Flow Logs ---
resource "aws_s3_bucket" "flowlogs" {
  bucket = local.flowlogs_bucket_name
}

resource "aws_s3_bucket_public_access_block" "flowlogs" {
  bucket                  = aws_s3_bucket.flowlogs.id
  block_public_acls       = true
  block_public_policy     = true
  ignore_public_acls      = true
  restrict_public_buckets = true
}

# Enforce bucket owner control (recommended baseline)
resource "aws_s3_bucket_ownership_controls" "flowlogs" {
  bucket = aws_s3_bucket.flowlogs.id

  rule {
    object_ownership = "BucketOwnerEnforced"
  }
}

# Server-side encryption (SSE-S3 for now; can move to SSE-KMS later if needed)
resource "aws_s3_bucket_server_side_encryption_configuration" "flowlogs" {
  bucket = aws_s3_bucket.flowlogs.id

  rule {
    apply_server_side_encryption_by_default {
      sse_algorithm = "AES256"
    }
  }
}

# Lifecycle: expire logs after retention_days
resource "aws_s3_bucket_lifecycle_configuration" "flowlogs" {
  bucket = aws_s3_bucket.flowlogs.id

  rule {
    id     = "expire-vpc-flow-logs"
    status = "Enabled"

    filter {
      prefix = local.flowlogs_prefix
    }

    expiration {
      days = var.retention_days
    }

    abort_incomplete_multipart_upload {
      days_after_initiation = 7
    }
  }
}

# Bucket policy allowing VPC Flow Logs delivery service to write to the bucket.
data "aws_iam_policy_document" "flowlogs_bucket_policy" {
  statement {
    sid = "AWSLogDeliveryWrite"
    actions = [
      "s3:PutObject"
    ]
    resources = [
      "${aws_s3_bucket.flowlogs.arn}/${local.flowlogs_prefix}*"
    ]

    principals {
      type        = "Service"
      identifiers = ["delivery.logs.amazonaws.com"]
    }

    # AWS log delivery typically sends this ACL header.
    condition {
      test     = "StringEquals"
      variable = "s3:x-amz-acl"
      values   = ["bucket-owner-full-control"]
    }
  }

  statement {
    sid = "AWSLogDeliveryAclCheck"
    actions = [
      "s3:GetBucketAcl",
      "s3:ListBucket"
    ]
    resources = [
      aws_s3_bucket.flowlogs.arn
    ]

    principals {
      type        = "Service"
      identifiers = ["delivery.logs.amazonaws.com"]
    }
  }
}

resource "aws_s3_bucket_policy" "flowlogs" {
  bucket = aws_s3_bucket.flowlogs.id
  policy = data.aws_iam_policy_document.flowlogs_bucket_policy.json
}

# --- VPC Flow Logs (ALL traffic) to S3 ---
resource "aws_flow_log" "vpc" {
  vpc_id               = data.terraform_remote_state.network.outputs.vpc_id
  traffic_type         = "ALL"
  log_destination_type = "s3"
  log_destination      = aws_s3_bucket.flowlogs.arn

  # 10 minutes aggregation (default). Can be lowered to 1 min later if needed.
  max_aggregation_interval = 600

  tags = {
    Name = "${local.name_prefix}-vpc-flowlogs"
  }

  depends_on = [
    aws_s3_bucket_policy.flowlogs
  ]
}
