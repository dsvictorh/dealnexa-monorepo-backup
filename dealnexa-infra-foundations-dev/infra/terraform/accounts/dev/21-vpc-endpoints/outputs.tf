output "s3_endpoint_id" {
  value = module.gateway_endpoints.s3_endpoint_id
}

output "dynamodb_endpoint_id" {
  value = module.gateway_endpoints.dynamodb_endpoint_id
}
