output "flowlogs_bucket_name" {
  value       = aws_s3_bucket.flowlogs.bucket
  description = "S3 bucket name storing VPC Flow Logs."
}

output "flowlogs_bucket_arn" {
  value       = aws_s3_bucket.flowlogs.arn
  description = "S3 bucket ARN storing VPC Flow Logs."
}

output "vpc_flow_log_id" {
  value       = aws_flow_log.vpc.id
  description = "VPC Flow Log ID."
}
