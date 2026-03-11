# Deal Nexa -- Foundations Baseline Snapshot

Last Updated: 2026-03-02

------------------------------------------------------------------------

## 1. Accounts Overview

| Environment | Account ID   | Region    |
| ----------- | ------------ | --------- |
| dev         | 959038055737 | us-east-1 |
| prod        | 077437902091 | us-east-1 |

Single-region baseline: us-east-1

------------------------------------------------------------------------

## 2. Terraform Backend Convention

All stacks follow the same backend pattern:

bucket: dnx-<env>-tfstate-<account>-us-east-1  
key: foundations/<env>/<stack>/terraform.tfstate  
dynamodb_table: dnx-<env>-tflock-us-east-1  
encrypt: true

Rules:

- No Terraform workspaces
- One stack = one state file
- Explicit key paths only (no dynamic naming)
- Remote state references must use fixed key paths
- Dev and Prod states are completely isolated

------------------------------------------------------------------------

## 3. Common Stack File Structure (Standardized)

All stacks follow the same folder layout and file responsibilities. This keeps plan/apply flows consistent and makes cross-stack dependencies explicit.

**Canonical stack path pattern:**

- [infra/terraform/accounts/dev/00-backend/](infra/terraform/accounts/dev/00-backend/) (example)
- [infra/terraform/accounts/prod/00-backend/](infra/terraform/accounts/prod/00-backend/) (example)

**Standard files and intended purpose (applies to every stack):**

| File                                                                                                                 | Intended Purpose                                                                       |
| -------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| [infra/terraform/accounts/dev/00-backend/backend.tf](infra/terraform/accounts/dev/00-backend/backend.tf)             | Backend configuration for remote state (S3 + DynamoDB lock). Fixed key path per stack. |
| [infra/terraform/accounts/dev/00-backend/main.tf](infra/terraform/accounts/dev/00-backend/main.tf)                   | Core resources and module wiring for the stack.                                        |
| [infra/terraform/accounts/dev/00-backend/variables.tf](infra/terraform/accounts/dev/00-backend/variables.tf)         | Input variables and defaults (stack contract).                                         |
| [infra/terraform/accounts/dev/00-backend/terraform.tfvars](infra/terraform/accounts/dev/00-backend/terraform.tfvars) | Environment-specific values (dev/prod) consumed by `variables.tf`.                     |
| [infra/terraform/accounts/dev/00-backend/outputs.tf](infra/terraform/accounts/dev/00-backend/outputs.tf)             | Outputs exported for cross-stack references via remote state.                          |
| [infra/terraform/accounts/dev/README.md](infra/terraform/accounts/dev/README.md)                                     | Stack documentation and usage notes per environment.                                   |

**Notes:**

- Remote state is always explicit (no dynamic keys, no workspaces).
- Stacks that depend on other stacks reference outputs via fixed state keys only.
- Tagging is enforced via stack-level defaults (see section 5).

------------------------------------------------------------------------

## 4. GitHub OIDC & Workflow Strategy

OIDC provider per AWS account.

Separate IAM roles per stack:

- <stack>-plan
- <stack>-apply

Plan role:

- Restricted to pull_request
- job_workflow_ref enforced
- Least privilege (read-only where possible)

Apply role:

- dev: allowed on branches dev / release/*
- prod: allowed on master
- Restricted by repository and ref

------------------------------------------------------------------------

## 5. Tagging Standard (Mandatory)

All foundation resources must include:

- Environment
- ManagedBy = terraform
- Owner
- CostCenter
- Criticality
- Repository
- ServiceName
- Version (only if applicable, normally not)

------------------------------------------------------------------------

## 6. Completed Stack Inventory

### 00-backend

Terraform S3 backend + DynamoDB lock table per account.

### 10-identity

GitHub OIDC integration with separate plan/apply roles per stack.

### 20-networking

Dedicated VPC per environment with structured subnet layout.

### 21-vpc-endpoints

Gateway endpoints:

- S3
- DynamoDB

Private routing baseline established.

### 22-network-security

Security groups structured per layer.
Default-deny posture.
Environment isolation maintained.

### 30-observability

VPC Flow Logs → S3 (per environment)
SSE-S3 enabled
Public access blocked
Retention:

- dev: 30 days
- prod: 90 days

### 31-audit-logging

CloudTrail → S3 (per environment)
Log file validation enabled
SSE-S3 encryption
Retention:

- dev: 30 days
- prod: 90 days

### 32-guardrails-alerting

SNS topic per environment:

- dnx-dev-guardrails-alerts
- dnx-prod-guardrails-alerts

Centralized alert hub for:

- Config compliance (NON_COMPLIANT changes only)
- Security findings
- Cost alerts
- Anomaly detection

Notification delivery: AWS Chatbot → Slack

- Workspace: T09NSCJA058
- dev channel: #aws-alerts-dev
- prod channel: #aws-alerts-prod

EventBridge rule filters Config events to `NON_COMPLIANT` compliance changes only (not every evaluation scan).

### 33-security-findings

Enabled:

- GuardDuty
- Security Hub

EventBridge rules:

- Security Hub: severity HIGH or CRITICAL only; workflow status RESOLVED and SUPPRESSED excluded
- GuardDuty: severity >= 4

Events forwarded to SNS from stack 32.

### 34-cost-guardrails

Monthly budgets:

- dev: 100 USD
- prod: 300 USD

Alerts at:

- 80%
- 100%

Notifications sent to SNS guardrails topic.

### 35-cost-anomaly-detection

Cost Explorer Anomaly Monitor per account.
Monitor type: DIMENSIONAL (SERVICE).

Anomaly Subscription:

- Threshold expression key: ANOMALY_TOTAL_IMPACT_ABSOLUTE
- Match option: GREATER_THAN_OR_EQUAL
- Sends notifications to SNS guardrails topic.

### 40-relational-platform

Foundation-level relational baseline only.

Includes:

- KMS key per environment
  - alias/dnx-dev-relational
  - alias/dnx-prod-relational
  - enable_key_rotation = true
- DB subnet group per environment
- RDS security group contract

Important:
Foundations DOES NOT create RDS instances.
Applications create their own RDS via their own repos.

### 50-compute-shared

Platform-agnostic shared compute primitives.

Scope:

- Elastic Container Registry (ECR) repositories for shared images
  - dnx-{env}-shared-base
  - dnx-{env}-shared-tools
- Immutable image tags enforced
- Vulnerability scanning enabled (scan_on_push = true)
- Lifecycle policies for image retention:
  - Untagged images expire after 14 days
  - Keep last N images per tag prefix (dev: 50, prod: 100)
  - Tag prefix to retain: "release-"

Explicitly out of scope:

- Kubernetes clusters (not needed)
- Application-specific compute resources
- ECS/Fargate task definitions (applications own these)
- Lambda functions (application-managed)

ECR repositories are shared platform primitives only.
Applications pull base images and build their own layers.

### 60-delivery-shared

AWS ↔ GitHub CI/CD integration baseline per account.

Scope:

- CodeStar Connection to GitHub organization "deal-nexa"
  - dnx-dev-github-connection
  - dnx-prod-github-connection
- Connection ARN exposed via remote state for application repos
- Manual activation required post-creation via AWS Console

Important:

- Foundations DOES NOT create CodeBuild projects or pipelines
- Applications create their own delivery resources in their repos
- Applications reference the connection ARN via remote state

Explicitly out of scope:

- Application-specific CodeBuild projects
- Application pipelines or deployment logic
- App-specific IAM roles (applications own these)

------------------------------------------------------------------------

## 7. Modules Inventory

All reusable Terraform modules live in [infra/terraform/modules/](infra/terraform/modules/).

### backend_state

Creates S3 backend bucket + DynamoDB lock table per account.

Used by: `00-backend` (dev/prod)

### github_oidc_roles

Creates the GitHub OIDC provider plus plan/apply IAM roles, and an optional CodeBuild trigger role.

Used by: `10-identity` (dev/prod)

Enforces:

- Repository restriction
- Branch/tag restrictions per role
- job_workflow_ref enforcement
- Scoped IAM, CodeBuild, and CodeStar connections permissions on apps roles

### network_security_baseline

Creates structured security groups per network layer.

Used by: `22-network-security` (dev/prod)

Enforces default-deny posture.

### vpc_baseline

Creates dedicated VPC with structured subnet layout.

Used by: `20-networking` (dev/prod)

Features:

- /16 CIDR per environment
- Multi-AZ subnets (public, private, isolated)
- NAT Gateway (dev: single shared, prod: per-AZ HA)
- VPC Flow Logs → S3

### vpc_endpoints_gateway

Creates VPC gateway endpoints for AWS services.

Used by: `21-vpc-endpoints` (dev/prod)

Current endpoints:

- S3
- DynamoDB

### eventbridge_to_sns_alerts

Creates EventBridge rule + SNS target for forwarding matched events.

Used by: `33-security-findings` (dev/prod)

Variables:

- `name`: Rule name
- `description`: Rule description
- `event_pattern`: JSON event pattern to match
- `sns_topic_arn`: Target SNS topic ARN
- `tags`: Resource tags

Outputs:

- `event_rule_arn`
- `event_rule_name`

------------------------------------------------------------------------

## 8. Architectural Principles

1. Foundations creates shared primitives only.
2. Applications own their compute and database instances.
3. Strict dev/prod symmetry.
4. No implicit Terraform behavior.
5. Explicit remote state dependencies only.
6. SNS guardrails topic is the central alert bus.
7. Kafka must remain platform-agnostic.
8. No Kubernetes for now.
9. ECR is for shared base images only; applications build their own layers.

------------------------------------------------------------------------

## 9. Observability Strategy

Current:

- Flow Logs → S3
- CloudTrail → S3
- Security findings → SNS
- Cost alerts → SNS
- Cost anomalies → SNS

Future (Phase 2):

- Grafana / Loki integration
- Application log forwarding pipeline

------------------------------------------------------------------------

## 10. Next Steps

The 14-stack baseline is complete:

- 00-backend ✓
- 10-identity ✓
- 20-networking ✓
- 21-vpc-endpoints ✓
- 22-network-security ✓
- 30-observability ✓
- 31-audit-logging ✓
- 32-guardrails-alerting ✓
- 33-security-findings ✓
- 34-cost-guardrails ✓
- 35-cost-anomaly-detection ✓
- 40-relational-platform ✓
- 50-compute-shared ✓
- 60-delivery-shared ✓

Future enhancements:

- Additional VPC endpoints as needed (interface endpoints for specific services)
- Enhanced observability pipeline (Grafana/Loki)
- Application log aggregation
- Additional ECR repositories only when justified by shared platform rationale

------------------------------------------------------------------------

Status: Stable multi-account foundation baseline established.
