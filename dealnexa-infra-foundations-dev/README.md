# Deal Nexa - Infrastructure Foundations

Enterprise-grade AWS infrastructure foundations for Deal Nexa, implementing best practices for multi-account setups, security, networking, observability, and cost management.

## Overview

This repository contains the foundational infrastructure for Deal Nexa's AWS environments (dev and prod). It implements a layered approach to infrastructure deployment using Terraform, with strict separation of concerns and comprehensive security controls.

**Key Highlights:**

- ✅ Multi-account architecture (dev: `959038055737`, prod: `077437902091`)
- ✅ GitHub Actions OIDC for secure, credential-free deployments
- ✅ Modular Terraform design with reusable components
- ✅ Comprehensive security baseline (network security, audit logging, GuardDuty)
- ✅ Cost management with budgets and anomaly detection
- ✅ Infrastructure deployed via automated workflows

## Documentation

- **[FOUNDATIONS_BASELINE.md](FOUNDATIONS_BASELINE.md)** - Complete reference documentation including account structure, stack inventory, naming conventions, and deployment procedures
- **[infra/terraform/README.md](infra/terraform/README.md)** - Detailed module documentation and usage examples
- **[infra/terraform/accounts/dev/README.md](infra/terraform/accounts/dev/README.md)** - Dev environment stack details
- **[infra/terraform/accounts/prod/README.md](infra/terraform/accounts/prod/README.md)** - Prod environment stack details
- **[infra/terraform/globals/README.md](infra/terraform/globals/README.md)** - Global naming and tagging conventions

## Infrastructure Layers

### 00 - Bootstrap Layer

- **Backend State** - Remote state infrastructure (S3, DynamoDB, KMS)

### 10 - Identity Layer

- **GitHub OIDC** - OIDC provider and IAM roles for GitHub Actions
- **Roles**: Foundations (plan/apply) and Apps (plan/apply) with configurable trust policies

### 20 - Networking Layer

- **VPC Baseline** - Core networking (VPC, subnets, NAT gateways, Internet gateway)
- **VPC Endpoints** - Gateway endpoints for S3 and DynamoDB
- **Network Security** - Security groups for applications, Kafka, and RDS

### 30 - Observability Layer

- **CloudWatch** - Log groups, alarms, and monitoring dashboards
- **Audit Logging** - CloudTrail configuration for compliance
- **Security Findings** - Security Hub and GuardDuty integration
- **Guardrails Alerting** - EventBridge rules for security events

### 40 - Data Layer

- **RDS Platform** - Relational database infrastructure

### 50 - Compute Layer

- **ECS Shared** - Container orchestration platform

## Security Model

**GitHub OIDC Integration:**

- Credential-free authentication from GitHub Actions to AWS
- Separate roles for foundations vs. application deployments
- Plan roles for PR validation, apply roles for deployments
- Configurable trust policies:
  - **Foundations**: Strict security with workflow filename enforcement
  - **Apps (Dev)**: Organization-wide wildcard trust for rapid iteration
  - **Apps (Prod)**: Specific repository lists for tight control

**Network Security:**

- Private subnets for all application workloads
- Public subnets only for load balancers and NAT gateways
- Security groups follow least-privilege principles
- VPC endpoints reduce data transfer costs and improve security

## Deployment

### Prerequisites

- Terraform >= 1.14.5
- AWS CLI configured with appropriate credentials
- GitHub repository access

### Automated Deployments

Infrastructure changes are deployed automatically via GitHub Actions:

- **Pull Requests**: Trigger `terraform plan` for validation
- **Merges to main**: Trigger `terraform apply` for deployment

**Workflows:**

- [.github/workflows/infra-terraform-plan-dev.yml](.github/workflows/infra-terraform-plan-dev.yml)
- [.github/workflows/infra-terraform-plan-prod.yml](.github/workflows/infra-terraform-plan-prod.yml)
- [.github/workflows/infra-terraform-apply-dev.yml](.github/workflows/infra-terraform-apply-dev.yml)
- [.github/workflows/infra-terraform-apply-prod.yml](.github/workflows/infra-terraform-apply-prod.yml)

### Manual Deployments

For manual operations, authenticate to AWS and run:

```bash
cd infra/terraform/accounts/{env}/{stack}
terraform init
terraform plan -var-file="terraform.tfvars"
terraform apply -var-file="terraform.tfvars"
```

## Terraform Modules

All infrastructure is built using reusable Terraform modules:

| Module                      | Purpose                         | Documentation                                                         |
| --------------------------- | ------------------------------- | --------------------------------------------------------------------- |
| `backend_state`             | Remote state infrastructure     | [README](infra/terraform/modules/backend_state/README.md)             |
| `github_oidc_roles`         | GitHub Actions OIDC integration | [README](infra/terraform/modules/github_oidc_roles/README.md)         |
| `vpc_baseline`              | Core VPC networking             | [README](infra/terraform/modules/vpc_baseline/README.md)              |
| `vpc_endpoints_gateway`     | VPC gateway endpoints           | [README](infra/terraform/modules/vpc_endpoints_gateway/README.md)     |
| `network_security_baseline` | Security groups                 | [README](infra/terraform/modules/network_security_baseline/README.md) |
| `iam_oidc_github`           | Legacy OIDC provider            | [README](infra/terraform/modules/iam_oidc_github/README.md)           |

## Stack Structure

Each infrastructure stack follows a standardized structure:

```text
infra/terraform/accounts/{env}/{stack}/
├── backend.tf          # Remote state configuration
├── main.tf            # Primary resource definitions
├── variables.tf       # Input variable declarations
├── outputs.tf         # Output value definitions
└── terraform.tfvars   # Environment-specific values
```

## Environments

| Environment | Account ID   | Region    | Purpose                 |
| ----------- | ------------ | --------- | ----------------------- |
| **dev**     | 959038055737 | us-east-1 | Development and testing |
| **prod**    | 077437902091 | us-east-1 | Production workloads    |

## Cost Management

- **Budgets**: Monthly cost budgets with email alerts
- **Anomaly Detection**: ML-based cost anomaly detection
- **Guardrails**: Cost control policies and alerts

---

**Last Updated:** February 2026
