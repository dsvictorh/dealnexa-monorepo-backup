# Deal Nexa - Dev Account Foundations Infrastructure

**Account ID:** 959038055737  
**Region:** us-east-1  
**Environment:** dev  
**Status:** Deployed & Stable

---

## Overview

The dev account hosts foundational AWS infrastructure for Deal Nexa's development environment. Infrastructure is provisioned across multiple interdependent stacks following a strict modular pattern with explicit remote state references and no dynamic backend behavior.

**Design Principles:**

- One stack = one state file with fixed key paths
- Stack numbering reflects deployment order and dependencies
- Private-first networking architecture
- Mandatory tagging across all resources
- GitHub OIDC integration for CI/CD automation
- Least-privilege IAM posture
- SNS guardrails topic as the central alert bus

---

## Stack Inventory

### Stack 00-backend: Terraform Remote State

**Purpose:** Centralized remote state management and locking infrastructure.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/00-backend/terraform.tfstate
```

**Resources Deployed:**

| Resource | Name | Configuration |
| ---------- | ------ | ---------------- |
| **S3 Bucket** | `dnx-dev-tfstate-959038055737-us-east-1` | • SSE-S3 encryption enabled<br>• Public access blocked<br>• Versioning enabled<br>• Bucket owner control enforced |
| **DynamoDB Table** | `dnx-dev-tflock-us-east-1` | • On-demand billing<br>• Point-in-time recovery enabled<br>• Used for Terraform state locking |
| **KMS Key** | `alias/dnx-dev-tfstate-us-east-1` | • Custom CMK for future SSE-KMS encryption<br>• Rotation enabled (optional ready) |

**Key Parameters:**

- `force_destroy: false` — Production-safe; manual S3 bucket deletion required
- Multi-account supported via consistent naming convention

**Dependencies:** None (bootstrapping stack)

**Deployment Status:** ✅ Applied

---

### Stack 10-identity: GitHub OIDC & IAM Roles

**Purpose:** GitHub Actions CI/CD integration via OpenID Connect provider and role-based access control.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/10-identity/terraform.tfstate
```

**OIDC Provider Configuration:**

| Attribute | Value |
| ----------- | ------- |
| **Provider URL** | `token.actions.githubusercontent.com` |
| **Audience** | `sts.amazonaws.com` |
| **GitHub Organization** | `deal-nexa` |

**IAM Roles Deployed:**

| Role Name | Purpose | Trust Conditions | Policy |
| ----------- | --------- | ------------------ | -------- |
| `dnx-dev-gha-oidc-foundations-apply` | Terraform apply for foundations repo | • Repo: `dealnexa-infra-foundations`<br>• Branches: `dev`, `release/*`<br>• Workflow ref enforced | AdministratorAccess (Foundations only) |
| `dnx-dev-gha-oidc-foundations-plan` | Terraform plan (PR validation) | • Repo: `dealnexa-infra-foundations`<br>• Event: `pull_request`<br>• Workflow ref enforced | ReadOnlyAccess (validation only) |
| `dnx-dev-gha-oidc-apps-apply` | Terraform apply for app repos | • Repos: 5 microservices + monolith<br>• Branches: `dev`, `release/*`<br>• Path filters enabled | PowerUserAccess (app deployments) |
| `dnx-dev-gha-oidc-apps-plan` | Terraform plan for app repos (PR validation) | • Repos: 5 microservices + monolith<br>• Event: `pull_request` | ReadOnlyAccess (validation only) |

**Managed Application Repositories:**

- `meracq-microservice-api-gateway`
- `meracq-microservice-auth`
- `meracq-microservice-payment`
- `meracq-monolith-api`
- `meracq-web`

**IAM Role Prefix Whitelist:** `dnx-*`, `meracq-*`

**Dependencies:** 00-backend

**Deployment Status:** ✅ Applied

---

### Stack 20-networking: Core VPC Infrastructure

**Purpose:** Foundational VPC with public/private subnets, NAT gateways, and DNS infrastructure.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/20-networking/terraform.tfstate
```

**VPC Configuration:**

| Attribute | Value |
| ----------- | ------- |
| **VPC Name** | `dnx-dev-vpc-main` |
| **CIDR Block** | `10.10.0.0/16` |
| **Availability Zones** | 2 (us-east-1a, us-east-1b) |
| **DNS Hostnames** | Enabled |
| **DNS Resolution** | Enabled |

**Subnets Deployed:**

| Subnet Type | CIDR Blocks | AZ Distribution | Purpose |
| ------------- | ------------ | ----------------- | --------- |
| **Public** | 10.10.0.0/20<br>10.10.16.0/20 | 1 per AZ | NAT gateway placement, bastion hosts (if deployed) |
| **Private** | 10.10.32.0/20<br>10.10.48.0/20 | 1 per AZ | Application workloads, RDS, compute instances |

**NAT Gateway Configuration:**

- **Allocation Mode:** Single NAT gateway (shared across AZs)
- **Location:** Public subnet in us-east-1a
- **Outbound:** All private subnets route internet traffic through this gateway
- **HA Note:** Single point of failure; upgrade to per-AZ NAT for HA required in prod

**Route Tables:**

- **Public:** Direct IGW route (0.0.0.0/0 → IGW)
- **Private:** NAT gateway route (0.0.0.0/0 → NAT GW)

**Network Output References:**

- `vpc_id` — Referenced by stacks 21, 22, 30, 40
- `private_route_table_ids` — Referenced by stack 21 (VPC endpoints)
- `private_subnet_ids` — Referenced by stack 40 (DB subnet group)

**Dependencies:** 00-backend

**Deployment Status:** ✅ Applied

---

### Stack 21-vpc-endpoints: AWS Service Private Connectivity

**Purpose:** Gateway VPC endpoints for S3 and DynamoDB to enable private service access without internet egress.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/21-vpc-endpoints/terraform.tfstate
```

**Remote State Reference:**

- **Source:** Stack 20 (20-networking)
- **Usage:** Retrieves `vpc_id` and `private_route_table_ids`

**Endpoints Deployed:**

| Service | Endpoint Type | Route Table Integration | Use Case |
| --------- | --------------- | ------------------------ | ---------- |
| **Amazon S3** | Gateway | Automatic (all private RTBs) | Terraform state access, VPC Flow Logs delivery, app data storage |
| **DynamoDB** | Gateway | Automatic (all private RTBs) | DynamoDB table access from private subnets |

**Routing Behavior:**

- Private instances can reach S3/DynamoDB without traversing NAT gateway
- Reduces NAT gateway costs and improves latency
- S3 access policy controls enforce least-privilege access per resource

**Dependencies:** 00-backend, 20-networking

**Deployment Status:** ✅ Applied

---

### Stack 22-network-security: Security Groups & Network Controls

**Purpose:** Baseline security group rules enforcing default-deny posture with explicit allowed traffic.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/22-network-security/terraform.tfstate
```

**Remote State Reference:**

- **Source:** Stack 20 (20-networking)
- **Usage:** Retrieves `vpc_id`

**Security Groups Deployed:**

| Security Group | Inbound Rules | Outbound Rules |
| ---------------- | --------------- | ---------------- |
| **App SG** | All traffic within app SG | All traffic allowed (default) |
| **Kafka SG** | TCP 9092 (Kafka) from app SG | All traffic allowed (default) |
| **PostgreSQL SG** | TCP 5432 (PostgreSQL) from app SG | All traffic allowed (default) |

**Network Segmentation Layers:**

- **ALB/LB Layer:** Future ALB security group (inbound 80/443 from internet)
- **App Layer:** Allowed to PostgreSQL (5432), Kafka (9092)
- **Database Layer:** Restricted to app layer only

**Default Posture:** All inbound denied unless explicitly allowed

**Tagging:** Name prefix `dnx-dev`

**Dependencies:** 00-backend, 20-networking

**Deployment Status:** ✅ Applied

---

### Stack 30-observability: Network Logging & Monitoring

**Purpose:** VPC Flow Logs ingestion into S3 for network traffic analysis and audit trails.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/30-observability/terraform.tfstate
```

**Remote State Reference:**

- **Source:** Stack 20 (20-networking)
- **Usage:** Retrieves `vpc_id`

**VPC Flow Logs Configuration:**

| Attribute | Value |
| ----------- | ------- |
| **S3 Bucket Name** | `dnx-dev-vpcflowlogs-959038055737-us-east-1` |
| **Bucket Region** | us-east-1 |
| **Flow Logs Prefix** | `AWSLogs/959038055737/vpcflowlogs/us-east-1/` |
| **Log Format** | Default AWS VPC Flow Logs format |
| **Retention Policy** | 30 days (dev) |

**S3 Bucket Security:**

| Control | Configuration |
| --------- | --------------- |
| **Encryption** | SSE-S3 (AES256) |
| **Public Access** | Completely blocked |
| **Bucket Ownership** | Bucket owner enforced |
| **Versioning** | Disabled (cost optimization) |
| **Access Logging** | Not configured (optional future) |

**Lifecycle Rules:**

- Automatic deletion of logs after 30 days
- Incomplete multipart uploads cleaned up after 7 days

**Bucket Policy:**

- Allows VPC Flow Logs service to write logs
- Restricted to AWS account 959038055737
- Service: `logging.s3.amazonaws.com`

**IAM Role:** VPC Flow Logs service role with `s3:PutObject` permission

**Cost Optimization:**

- Gateway endpoints reduce NAT costs → fewer egress charges
- Retention period balances compliance with cost

**Dependencies:** 00-backend, 20-networking

**Deployment Status:** ✅ Applied

---

### Stack 31-audit-logging: CloudTrail Baseline

**Purpose:** CloudTrail management events to S3 with validation and lifecycle retention.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/31-audit-logging/terraform.tfstate
```

**CloudTrail Configuration:**

| Attribute | Value |
| ----------- | ------- |
| **Trail Name** | `dnx-dev-cloudtrail` |
| **Multi-Region** | Enabled |
| **Log File Validation** | Enabled |
| **Management Events** | Read + Write (All) |
| **Data Events** | Not enabled (cost control) |
| **Retention Policy** | 30 days (dev) |

**S3 Bucket:**

- **Name:** `dnx-dev-cloudtrail-959038055737-us-east-1`
- **Prefix:** `cloudtrail/AWSLogs/959038055737/`
- **SSE:** SSE-S3 (AES256)
- **Versioning:** Enabled
- **Public Access:** Blocked
- **Ownership:** BucketOwnerEnforced

**Dependencies:** 00-backend

**Deployment Status:** ✅ Applied

---

### Stack 32-guardrails-alerting: Central Guardrails SNS

**Purpose:** Central SNS alert bus for compliance, security, and cost guardrails.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/32-guardrails-alerting/terraform.tfstate
```

**SNS Configuration:**

| Attribute | Value |
| ----------- | ------- |
| **Topic Name** | `dnx-dev-guardrails-alerts` |

**EventBridge Rule:**

- **Rule Name:** `dnx-dev-guardrails-config-compliance`
- **Events:** `Config Rules Compliance Change` with `complianceType = NON_COMPLIANT` only
- **Target:** SNS topic

**Notification Delivery — AWS Chatbot → Slack:**

| Attribute | Value |
| ----------- | ------- |
| **Chatbot Config Name** | `dnx-dev-infra-alerts` |
| **IAM Role** | `dnx-dev-chatbot-slack-alerts` |
| **Slack Workspace ID** | `T09NSCJA058` |
| **Slack Channel** | `#aws-alerts-dev` (`C0AJA892GRX`) |
| **SNS Source** | `dnx-dev-guardrails-alerts` |

**Dependencies:** 00-backend

**Deployment Status:** ✅ Applied

---

### Stack 33-security-findings: Security Hub & GuardDuty

**Purpose:** Enable Security Hub + GuardDuty with filtered EventBridge rules routed to the guardrails SNS topic.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/33-security-findings/terraform.tfstate
```

**Remote State Reference:**

- **Source:** Stack 32 (guardrails-alerting)
- **Usage:** Retrieves `sns_topic_arn`

**Services Enabled:**

- **Security Hub:** Enabled
- **GuardDuty:** Enabled

**EventBridge Filtering:**

| Source | Filter | Action |
| ------ | ------ | ------ |
| Security Hub | Severity HIGH or CRITICAL; Workflow status != RESOLVED or SUPPRESSED | Publish to SNS |
| GuardDuty | Severity >= 4 | Publish to SNS |

**SNS Policy Extensions:**

- Allow EventBridge to publish (scoped by SourceAccount + SourceArn)
- Allow Cost Explorer anomaly subscriptions to publish

**Dependencies:** 00-backend, 32-guardrails-alerting

**Deployment Status:** ✅ Applied

---

### Stack 34-cost-guardrails: AWS Budgets

**Purpose:** Monthly cost budgets with alerts routed to the guardrails SNS topic.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/34-cost-guardrails/terraform.tfstate
```

**Budget Configuration:**

| Attribute | Value |
| ----------- | ------- |
| **Monthly Budget** | 100 USD |
| **Alert Thresholds** | 80%, 100% |
| **Notification Target** | `dnx-dev-guardrails-alerts` (SNS) |

**Remote State Reference:**

- **Source:** Stack 32 (guardrails-alerting)
- **Usage:** Retrieves `sns_topic_arn`

**Dependencies:** 00-backend, 32-guardrails-alerting

**Deployment Status:** ✅ Applied

---

### Stack 35-cost-anomaly-detection: Cost Explorer Alerts

**Purpose:** Cost Explorer anomaly monitor and subscription to SNS alerts.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/35-cost-anomaly-detection/terraform.tfstate
```

**Anomaly Detection Configuration:**

| Attribute | Value |
| ----------- | ------- |
| **Monitor Type** | DIMENSIONAL (SERVICE) |
| **Subscription Frequency** | IMMEDIATE |
| **Threshold** | USD 20 (ANOMALY_TOTAL_IMPACT_ABSOLUTE) |
| **Notification Target** | `dnx-dev-guardrails-alerts` (SNS) |

**Remote State Reference:**

- **Source:** Stack 32 (guardrails-alerting)
- **Usage:** Retrieves `sns_topic_arn`

**Dependencies:** 00-backend, 32-guardrails-alerting

**Deployment Status:** ✅ Applied

---

### Stack 40-relational-platform: Relational Baseline

**Purpose:** Shared relational primitives (KMS key + DB subnet group + RDS SG contract). No DB instances are created here.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/40-relational-platform/terraform.tfstate
```

**Components:**

| Component | Value |
| ----------- | ------- |
| **KMS Key Alias** | `alias/dnx-dev-relational` |
| **DB Subnet Group** | `dnx-dev-db-subnets` (private subnets) |
| **RDS Security Group** | Reuses `sg_rds_id` from stack 22 |

**Remote State References:**

- **Source:** Stack 20 (20-networking) → `private_subnet_ids`
- **Source:** Stack 22 (22-network-security) → `sg_rds_id`

**Important:** Applications must create their own RDS instances. Foundations only provides shared primitives.

**Dependencies:** 00-backend, 20-networking, 22-network-security

**Deployment Status:** ✅ Applied

---

### Stack 50-compute-shared: ECR Baseline

**Purpose:** Shared compute primitives for containerized workloads.

**State File Location:**

```text
s3://dnx-dev-tfstate-959038055737-us-east-1
Key: foundations/dev/50-compute-shared/terraform.tfstate
```

**ECR Repositories Deployed:**

| Repository | Name | Configuration |
| ---------- | ------ | ---------------- |
| **shared-base** | `dnx-dev-shared-base` | • Image tag mutability: IMMUTABLE<br>• Scan on push: Enabled<br>• Base images for applications |
| **shared-tools** | `dnx-dev-shared-tools` | • Image tag mutability: IMMUTABLE<br>• Scan on push: Enabled<br>• Shared tooling images |

**Lifecycle Policies:**

| Policy | Configuration |
| -------- | --------------- |
| **Untagged Images** | Expire after 14 days |
| **Tagged Images** | Keep last 50 images per tag prefix |
| **Tag Prefix Retained** | `release-` |

**Security Configuration:**

- Vulnerability scanning enabled (scan_on_push = true)
- Immutable image tags enforced
- Repository policies enforce least-privilege access

**Scope Boundaries:**

This stack provides **shared primitives only**:

✅ **In Scope:**

- ECR repositories for shared base images
- Image lifecycle management
- Vulnerability scanning configuration

❌ **Out of Scope:**

- Kubernetes clusters (not needed)
- ECS/Fargate clusters or task definitions
- Application-specific ECR repositories
- Lambda functions
- ALB/NLB resources
- Application secrets or configuration

**Usage Pattern:**

Applications pull base images from these shared repositories and build their own application layers in their own repos.

**Output References:**

- `ecr_repository_urls` — Map of repository URLs by suffix
- `ecr_repository_arns` — Map of repository ARNs by suffix
- `ecr_repository_names` — Map of repository names by suffix

**Dependencies:** 00-backend

**Deployment Status:** ✅ Applied

---

## Mandatory Tagging Standard

All resources deployed across stacks include the following tags:

| Tag | Dev Value | Purpose |
| ----- | ----------- | --------- |
| `Environment` | `dev` | Environment identifier |
| `ManagedBy` | `terraform` | Infrastructure-as-code marker |
| `Owner` | `platform` | Ownership team |
| `CostCenter` | `platform` | Billing allocation |
| `Criticality` | `medium` | Impact classification (stack-specific exceptions apply) |
| `Repository` | `dealnexa-infra-foundations` | Source control reference |
| `ServiceName` | Stack-specific | Service identifier |
| `Version` | `1.0.0` | Release tracking (only when applicable) |

**Optional (if applicable):** `ComputeType`, `Language`

---

## Terraform Backend Convention

All stacks follow this backend pattern:

```hcl
terraform {
  backend "s3" {
    bucket         = "dnx-dev-tfstate-959038055737-us-east-1"
    key            = "foundations/dev/<STACK>/terraform.tfstate"
    region         = "us-east-1"
    encrypt        = true
    dynamodb_table = "dnx-dev-tflock-us-east-1"
  }
}
```

**Rules:**

- No Terraform workspaces
- One state file per stack (no aggregation)
- Explicit key paths (no dynamic naming)
- Remote state references use fixed key paths
- DynamoDB locking prevents concurrent modifications

---

## Stack Deployment Order & Dependencies

```text
00-backend (Bootstrap)
    ↓
    ├→ 10-identity ← 00-backend
    ├→ 20-networking ← 00-backend
    ├→ 31-audit-logging ← 00-backend
    ├→ 32-guardrails-alerting ← 00-backend
    └→ 50-compute-shared ← 00-backend

20-networking
    ↓
    ├→ 21-vpc-endpoints ← 20-networking
    ├→ 22-network-security ← 20-networking
    ├→ 30-observability ← 20-networking
    └→ 40-relational-platform ← 20-networking, 22-network-security

32-guardrails-alerting
    ↓
    ├→ 33-security-findings ← 32-guardrails-alerting
    ├→ 34-cost-guardrails ← 32-guardrails-alerting
    └→ 35-cost-anomaly-detection ← 32-guardrails-alerting
```

**Deployment Instructions:**

1. Deploy 00-backend first (remote state bootstrap)
2. Deploy 10-identity, 20-networking, 31-audit-logging, 32-guardrails-alerting, and 50-compute-shared (all depend only on 00-backend)
3. Deploy 21-vpc-endpoints, 22-network-security, and 30-observability after 20-networking
4. Deploy 40-relational-platform after 20-networking and 22-network-security
5. Deploy 33-security-findings, 34-cost-guardrails, and 35-cost-anomaly-detection after 32-guardrails-alerting

---

## Outputs for Cross-Stack References

| Stack | Output | Used By | Value |
| ------- | -------- | --------- | ------- |
| **20-networking** | `vpc_id` | 21, 22, 30, 40 | `vpc-xxxxx` |
| **20-networking** | `private_route_table_ids` | 21 | `[rtb-xxxxx, rtb-yyyyy]` |
| **20-networking** | `private_subnet_ids` | 40 | `[subnet-xxxxx, subnet-yyyyy]` |
| **22-network-security** | `sg_rds_id` | 40 | `sg-xxxxx` |
| **32-guardrails-alerting** | `sns_topic_arn` | 33, 34, 35 | `arn:aws:sns:...:dnx-dev-guardrails-alerts` |
| **50-compute-shared** | `ecr_repository_urls` | Applications | `{shared-base = "...", shared-tools = "..."}` |
| **50-compute-shared** | `ecr_repository_arns` | Applications | `{shared-base = "arn:...", shared-tools = "arn:..."}` |

Remote state queries use explicit bucket paths:

```text
dnx-dev-tfstate-959038055737-us-east-1 / foundations/dev/20-networking/terraform.tfstate
dnx-dev-tfstate-959038055737-us-east-1 / foundations/dev/32-guardrails-alerting/terraform.tfstate
dnx-dev-tfstate-959038055737-us-east-1 / foundations/dev/50-compute-shared/terraform.tfstate
```

---

## GitHub Actions Integration

**Workflow Path Filter Pattern:**

- Plan workflows trigger on PR to any branch
- Apply workflows trigger on merge to `dev` or `release/*` branches

**Role Assignment:**

- Foundations repo uses `*-foundations-*` roles (admin)
- App repos use `*-apps-*` roles (power user)

**Validation:**

- Plan roles are read-only
- Apply roles limited to origin branch validation
- Job workflow reference enforced to prevent token reuse

---

## Known Limitations & Future Improvements

| Item | Current State | Recommendation |
| ------ | --------------- | ----------------- |
| **NAT Gateway HA** | Single shared NAT | Deploy per-AZ NAT in prod for high availability |
| **VPC Endpoints** | Gateway only | Add Interface endpoints for services requiring it (SNS, SQS, Lambda) |
| **CloudTrail Data Events** | Not enabled | Enable for critical buckets or services if required |
| **Centralized Logging** | Per-account S3 buckets | Consider centralized logging account for long-term retention |
| **ECR Repositories** | Minimal baseline (2 repos) | Add additional shared repositories only when justified by platform rationale |

---

## Validation & Testing

### Pre-deployment Checklist

- [ ] Terraform format validated: `terraform fmt -recursive`
- [ ] Syntax validated: `terraform validate`
- [ ] Plan reviewed: `terraform plan`
- [ ] Remote state bucket accessible
- [ ] DynamoDB locking table operational

### Post-deployment Verification

- [ ] S3 backend bucket exists and contains `.tfstate` files
- [ ] DynamoDB lock table created and accessible
- [ ] GitHub OIDC provider visible in AWS Console
- [ ] VPC created with correct CIDR (10.10.0.0/16)
- [ ] NAT gateway active in public subnet
- [ ] VPC endpoints created and routes propagated
- [ ] VPC Flow Logs S3 bucket receiving logs
- [ ] CloudTrail bucket receiving logs
- [ ] Guardrails SNS topic receiving NON_COMPLIANT Config events
- [ ] Security Hub and GuardDuty findings flowing to SNS (HIGH/CRITICAL only)
- [ ] AWS Chatbot delivering alerts to `#aws-alerts-dev` in Slack
- [ ] Cost budgets and anomaly subscriptions active
- [ ] Relational KMS key and DB subnet group created
- [ ] ECR repositories created (dnx-dev-shared-base, dnx-dev-shared-tools)
- [ ] ECR lifecycle policies applied
- [ ] All resources tagged consistently

---

## Support & Documentation

**Related Documentation:**

- [FOUNDATIONS_BASELINE.md](../../FOUNDATIONS_BASELINE.md) — Strategic foundation decisions
- [README.md](../../README.md) — Root infrastructure documentation
- [Terraform Modules README](../../modules/README.md) — Module-specific details

**Support Contact:** Platform Engineering Team

---

**Last Updated:** 2026-03-02
**Deployment Status:** Stable ✅
