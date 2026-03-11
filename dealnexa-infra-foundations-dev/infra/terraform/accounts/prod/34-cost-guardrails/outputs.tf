output "budget_name" {
  description = "AWS Budget name."
  value       = aws_budgets_budget.monthly_cost.name
}

output "monthly_budget_amount_usd" {
  description = "Monthly budget amount in USD."
  value       = var.monthly_budget_amount_usd
}

output "budget_alert_thresholds" {
  description = "Thresholds used for notifications."
  value       = var.budget_alert_thresholds
}

output "sns_topic_arn" {
  description = "SNS topic ARN reused from 32-guardrails-alerting."
  value       = local.sns_topic_arn
}