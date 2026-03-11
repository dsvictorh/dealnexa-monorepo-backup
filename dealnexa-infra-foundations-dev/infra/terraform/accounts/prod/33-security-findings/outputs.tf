output "sns_topic_arn" {
  description = "SNS Topic ARN used for alerts (from stack 32)"
  value       = local.alerts_sns_topic_arn
}

output "securityhub_enabled" {
  description = "Whether Security Hub is enabled in this account"
  value       = true
}

output "guardduty_detector_id" {
  description = "GuardDuty detector ID"
  value       = aws_guardduty_detector.this.id
}

output "securityhub_event_rule_arn" {
  description = "EventBridge rule ARN for Security Hub findings"
  value       = module.securityhub_findings_to_sns.event_rule_arn
}

output "guardduty_event_rule_arn" {
  description = "EventBridge rule ARN for GuardDuty findings"
  value       = module.guardduty_findings_to_sns.event_rule_arn
}