output "sns_topic_name" {
  value = aws_sns_topic.guardrails_alerts.name
}

output "sns_topic_arn" {
  value = aws_sns_topic.guardrails_alerts.arn
}

output "event_rule_arn" {
  value = aws_cloudwatch_event_rule.config_compliance.arn
}