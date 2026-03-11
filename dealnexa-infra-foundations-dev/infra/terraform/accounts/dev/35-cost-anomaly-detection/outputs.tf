output "sns_topic_arn" {
  description = "SNS topic ARN used for alerts (from stack 32 remote state)."
  value       = data.terraform_remote_state.guardrails.outputs.sns_topic_arn
}

output "anomaly_monitor_arn" {
  description = "Cost Explorer anomaly monitor ARN."
  value       = aws_ce_anomaly_monitor.this.arn
}

output "anomaly_subscription_arn" {
  description = "Cost Explorer anomaly subscription ARN."
  value       = aws_ce_anomaly_subscription.this.arn
}