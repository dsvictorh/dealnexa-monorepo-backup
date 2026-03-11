output "ecr_repository_urls" {
  description = "Map of ECR repository URLs keyed by suffix."
  value = {
    for suffix, repo in aws_ecr_repository.this :
    suffix => repo.repository_url
  }
}

output "ecr_repository_arns" {
  description = "Map of ECR repository ARNs keyed by suffix."
  value = {
    for suffix, repo in aws_ecr_repository.this :
    suffix => repo.arn
  }
}

output "ecr_repository_names" {
  description = "Map of full ECR repository names keyed by suffix."
  value = {
    for suffix, repo in aws_ecr_repository.this :
    suffix => repo.name
  }
}