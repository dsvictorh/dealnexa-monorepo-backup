output "cloudtrail_bucket_name" {
  value       = aws_s3_bucket.cloudtrail.bucket
  description = "S3 bucket name where CloudTrail logs are delivered."
}

output "cloudtrail_bucket_arn" {
  value       = aws_s3_bucket.cloudtrail.arn
  description = "S3 bucket ARN where CloudTrail logs are delivered."
}

output "cloudtrail_name" {
  value       = aws_cloudtrail.trail.name
  description = "CloudTrail trail name."
}

output "cloudtrail_arn" {
  value       = aws_cloudtrail.trail.arn
  description = "CloudTrail trail ARN."
}