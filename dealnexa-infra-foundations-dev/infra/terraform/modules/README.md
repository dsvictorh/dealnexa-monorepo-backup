# Terraform Modules - Deal Nexa Infrastructure Foundations

This directory contains reusable Terraform modules that form the building blocks for the Deal Nexa infrastructure foundations. All modules follow strict naming conventions, minimal external dependencies, and explicit input/output contracts.

---

## Module Overview

| Module | Purpose | Key Resources | Used In |
| -------- | --------- | --------------- | --------- |
| **backend_state** | Terraform remote state infrastructure | S3, DynamoDB, KMS | 00-backend (dev/prod) |
| **github_oidc_roles** | GitHub Actions OIDC provider & IAM roles | OIDC Provider, IAM Roles, CodeBuild trigger role | 10-identity (dev/prod) |
| **vpc_baseline** | Core VPC with subnets & NAT gateways | VPC, Subnets, IGW, NAT | 20-networking (dev/prod) |
| **vpc_endpoints_gateway** | Gateway endpoints for S3 & DynamoDB | VPC Endpoints | 21-vpc-endpoints (dev/prod) |
| **network_security_baseline** | Security groups for app, Kafka, RDS | Security Groups | 22-network-security (dev/prod) |
| **eventbridge_to_sns_alerts** | EventBridge rule -> SNS target | EventBridge, SNS Target | 33-security-findings (dev/prod) |

---

## Module Details

### 1. backend_state

**Location:** [modules/backend_state](backend_state/)

**Purpose:** Bootstraps Terraform remote state infrastructure with encryption, locking, and audit trails.

**Resources Created:**

| Resource | Name Pattern | Configuration |
| ---------- | -------------- | ---------------- |
| **S3 Bucket** | `${var.bucket_name}` | • Versioning enabled<br>• Public access blocked<br>• SSE-KMS encryption<br>• Bucket owner control |
| **DynamoDB Table** | `${var.dynamodb_table_name}` | • On-demand billing<br>• Point-in-time recovery<br>• Hash key: LockID |
| **KMS Key** | `${var.kms_alias_name}` | • 30-day deletion window<br>• Key rotation enabled |
| **S3 Bucket Policy** | Deny insecure transport | HTTPS-only enforcement |

**Variables:**

```hcl
variable "bucket_name" {
  description = "Name of the S3 bucket to store Terraform state."
  type        = string
  # Example: "dnx-dev-tfstate-959038055737-us-east-1"
}

variable "dynamodb_table_name" {
  description = "Name of the DynamoDB table for Terraform state locking."
  type        = string
  # Example: "dnx-dev-tflock-us-east-1"
}

variable "kms_alias_name" {
  description = "KMS alias name (without 'alias/' prefix) for state encryption."
  type        = string
  # Example: "dnx-dev-tfstate-us-east-1"
}

variable "force_destroy" {
  description = "If true, allows Terraform to delete the bucket even if it contains objects."
  type        = bool
  default     = false  # ⚠️ Never set to true in production
}
```

**Outputs:**

```hcl
output "bucket_name" {
  description = "Terraform state bucket name"
  value       = aws_s3_bucket.tf_state.bucket
}

output "dynamodb_table_name" {
  description = "Terraform lock table name"
  value       = aws_dynamodb_table.tf_lock.name
}

output "kms_key_arn" {
  description = "KMS key ARN used to encrypt Terraform state"
  value       = aws_kms_key.tf_state.arn
}
```

**Usage Example:**

```hcl
module "backend_state" {
  source = "../../../modules/backend_state"

  bucket_name         = "dnx-dev-tfstate-959038055737-us-east-1"
  dynamodb_table_name = "dnx-dev-tflock-us-east-1"
  kms_alias_name      = "dnx-dev-tfstate-us-east-1"
  force_destroy       = false
}
```

**Security Highlights:**

- ✅ HTTPS-only bucket access (policy-enforced)
- ✅ KMS encryption with automatic key rotation
- ✅ Point-in-time recovery for DynamoDB
- ✅ Versioning on S3 bucket for state history

---

### 2. github_oidc_roles

**Location:** [modules/github_oidc_roles](github_oidc_roles/)

**Purpose:** Establishes GitHub Actions OIDC provider and role-based access control for Terraform deployments.

**Resources Created:**

| Resource | Name Pattern | Configuration |
| ---------- | -------------- | ---------------- |
| **OIDC Provider** | `token.actions.githubusercontent.com` | • Client ID: sts.amazonaws.com<br>• GitHub cert thumbprint |
| **IAM Role (APPLY)** | `${var.role_name_foundations}`<br>`${var.role_name_apps}` | • Branch-bound conditions<br>• Admin/PowerUser policies<br>• Workflow ref enforcement |
| **IAM Role (PLAN)** | `${var.role_name_foundations_plan}`<br>`${var.role_name_apps_plan}` | • PR-only conditions<br>• Read-only access<br>• Optional: workflow file restriction |
| **IAM Role (CodeBuild trigger)** | `${var.role_name_codebuild_trigger}` | • Optional (skipped if name is empty)<br>• Least-privilege: StartBuild + BatchGetBuilds only<br>• Scoped to `dnx-*` projects |

**Apps Role Inline Policy Scope:**

The apps roles receive an additional scoped inline policy beyond `PowerUserAccess` covering:
- IAM role/policy management (scoped to `iam_role_prefixes_allowed` prefixes only)
- CodeBuild project management (scoped to `dnx-*` projects)
- CodeStar connections / CodeConnections `UseConnection` (both namespace prefixes included)

**Variables:**

```hcl
variable "aws_account_id" {
  description = "AWS Account ID (used for IAM ARN scoping)."
  type        = string
}

variable "github_org" {
  description = "GitHub organization name."
  type        = string
  # Example: "deal-nexa"
}

variable "foundations_repo" {
  description = "Foundations repo name (e.g., dealnexa-infra-foundations)."
  type        = string
}

variable "apps_repos" {
  description = "List of app repos allowed to assume the apps role. Ignored if apps_allow_all_org_repos is true."
  type        = list(string)
  # Example: ["repo1", "repo2", "repo3"]
}

variable "apps_allow_all_org_repos" {
  description = "If true, any repo in the GitHub org can use apps roles (wildcard pattern: repo:org/*:*)."
  type        = bool
  default     = false
}

variable "is_prod" {
  description = "If true, use prod branch patterns; else use dev patterns."
  type        = bool
  # Controls which branch patterns apply
}

variable "dev_branch_patterns" {
  description = "Allowed branches for dev roles (e.g., 'dev', 'release/*')."
  type        = list(string)
  default     = ["dev", "release/*"]
}

variable "prod_branch_patterns" {
  description = "Allowed branches for prod roles."
  type        = list(string)
  default     = ["master"]
}

variable "role_name_foundations" {
  description = "Role name for the foundations APPLY role."
  type        = string
  # Example: "dnx-dev-gha-oidc-foundations-apply"
}

variable "role_name_apps" {
  description = "Role name for the apps APPLY role."
  type        = string
  # Example: "dnx-dev-gha-oidc-apps-apply"
}

variable "role_name_foundations_plan" {
  description = "Optional role name for PR plan role (foundations)."
  type        = string
  default     = ""  # If empty, plan role is not created
}

variable "role_name_apps_plan" {
  description = "Optional role name for PR plan role (apps)."
  type        = string
  default     = ""  # If empty, plan role is not created
}

variable "enforce_job_workflow_ref" {
  description = "If true, PLAN roles require job_workflow_ref to match allowed workflow files."
  type        = bool
  default     = true
}

variable "plan_workflow_files_dev" {
  description = "Allowed workflow file names for DEV plan jobs."
  type        = list(string)
  default     = ["infra-terraform-plan-dev.yml"]
}

variable "plan_workflow_files_prod" {
  description = "Allowed workflow file names for PROD plan jobs."
  type        = list(string)
  default     = ["infra-terraform-plan-prod.yml"]
}

variable "attach_admin_to_foundations" {
  description = "If true, attach AdministratorAccess to foundations roles."
  type        = bool
  default     = true
}

variable "attach_poweruser_to_apps" {
  description = "If true, attach PowerUserAccess to apps roles."
  type        = bool
  default     = true
}

variable "iam_role_prefixes_allowed" {
  description = "IAM role/policy name prefixes that apps roles are allowed to manage."
  type        = list(string)
  default     = ["dnx-", "meracq-"]
  # Example: ["dnx-", "meracq-"]
}

variable "role_name_codebuild_trigger" {
  description = "Optional role name for the CodeBuild trigger role. If empty, the role is not created."
  type        = string
  default     = ""
}

variable "codebuild_trigger_branch_patterns" {
  description = "Branch patterns for CodeBuild trigger role. Defaults to dev/prod branch patterns if empty."
  type        = list(string)
  default     = []
}
```

**Outputs:**

```hcl
output "oidc_provider_arn" {
  description = "ARN of the GitHub OIDC provider"
  value       = aws_iam_openid_connect_provider.github.arn
}

output "role_foundations_arn" {
  description = "ARN of the foundations APPLY role"
  value       = aws_iam_role.foundations.arn
}

output "role_apps_arn" {
  description = "ARN of the apps APPLY role"
  value       = aws_iam_role.apps.arn
}

output "role_foundations_plan_arn" {
  description = "ARN of the foundations PLAN role (null if not created)"
  value       = try(aws_iam_role.foundations_plan[0].arn, null)
}

output "role_apps_plan_arn" {
  description = "ARN of the apps PLAN role (null if not created)"
  value       = try(aws_iam_role.apps_plan[0].arn, null)
}

output "role_codebuild_trigger_arn" {
  description = "ARN of the CodeBuild trigger role (null if not created)"
  value       = try(aws_iam_role.codebuild_trigger[0].arn, null)
}
```

**Usage Example:**

```hcl
module "github_oidc" {
  source = "../../../modules/github_oidc_roles"

  aws_account_id = "959038055737"
  github_org     = "deal-nexa"
  foundations_repo = "dealnexa-infra-foundations"
  apps_repos     = ["repo1", "repo2", "repo3"]

  is_prod = false
  dev_branch_patterns  = ["dev", "release/*"]
  prod_branch_patterns = ["master"]

  role_name_foundations      = "dnx-dev-gha-oidc-foundations-apply"
  role_name_apps             = "dnx-dev-gha-oidc-apps-apply"
  role_name_foundations_plan = "dnx-dev-gha-oidc-foundations-plan"
  role_name_apps_plan        = "dnx-dev-gha-oidc-apps-plan"

  iam_role_prefixes_allowed = ["dnx-", "meracq-"]
}
```

**Trust Policy Logic:**

- **APPLY Roles:** Restricted to specified branch patterns (dev/release/* or master)
- **PLAN Roles:** Restricted to pull_request events + workflow file validation
- **Both:** Require specific GitHub organization and repository

**Security Highlights:**

- ✅ Branch-bound trust conditions
- ✅ Workflow file pinning (prevents token reuse)
- ✅ Repository-scoped access
- ✅ Optional: per-AZ plan role creation
- ✅ Scope-limited IAM operations

---

### 3. vpc_baseline

**Location:** [modules/vpc_baseline](vpc_baseline/)

**Purpose:** Creates foundational VPC infrastructure with flexible NAT gateway configuration for dev/prod HA.

**Resources Created:**

| Resource | Name Pattern | Configuration |
| ---------- | -------------- | ---------------- |
| **VPC** | Based on `var.name` | • Custom CIDR block<br>• DNS resolution enabled<br>• DNS hostnames enabled |
| **Internet Gateway** | `${var.name}-igw` | • Attached to VPC |
| **Public Subnets** | `${var.name}-public-${az}` | • `az_count` subnets<br>• Auto-assign public IP<br>• One per AZ |
| **Private Subnets** | `${var.name}-private-${az}` | • `az_count` subnets<br>• No public IP<br>• One per AZ |
| **Public Route Table** | `${var.name}-rtb-public` | • Route to IGW (0.0.0.0/0) |
| **Private Route Tables** | `${var.name}-rtb-private-${az}` | • Route to NAT GW per AZ (if enabled) |
| **NAT Gateway(s)** | `${var.name}-nat-${n}` | • 1 per AZ (if `nat_gateway_per_az=true`)<br>• 1 shared (if `nat_gateway_per_az=false`)<br>• 0 (if `enable_nat_gateway=false`) |
| **Elastic IPs** | `${var.name}-nat-eip-${n}` | • One per NAT gateway |

**Variables:**

```hcl
variable "name" {
  description = "Base name for VPC resources (e.g., dnx-dev-vpc-main)."
  type        = string
}

variable "vpc_cidr" {
  description = "CIDR block for the VPC (e.g., 10.10.0.0/16)."
  type        = string
}

variable "az_count" {
  description = "How many Availability Zones to use (recommended: 2)."
  type        = number
  default     = 2
  # Validation: must be 2 or 3
}

variable "public_subnet_cidrs" {
  description = "List of CIDRs for public subnets (length must match az_count)."
  type        = list(string)
  # Example for 2 AZs: ["10.10.0.0/20", "10.10.16.0/20"]
}

variable "private_subnet_cidrs" {
  description = "List of CIDRs for private subnets (length must match az_count)."
  type        = list(string)
  # Example for 2 AZs: ["10.10.32.0/20", "10.10.48.0/20"]
}

variable "enable_nat_gateway" {
  description = "Whether to create NAT gateway(s) for private subnets."
  type        = bool
  default     = true
}

variable "nat_gateway_per_az" {
  description = "If true, creates 1 NAT per AZ. If false, creates a single NAT in first public subnet."
  type        = bool
  default     = false
  # Dev: false (single shared NAT) | Prod: true (per-AZ for HA)
}

variable "enable_dns_hostnames" {
  description = "Enable DNS hostnames in the VPC."
  type        = bool
  default     = true
}

variable "enable_dns_support" {
  description = "Enable DNS support in the VPC."
  type        = bool
  default     = true
}
```

**Outputs:**

```hcl
output "vpc_id" {
  description = "VPC ID"
  value       = aws_vpc.this.id
}

output "vpc_cidr" {
  description = "VPC CIDR block"
  value       = aws_vpc.this.cidr_block
}

output "availability_zones" {
  description = "List of availability zones used"
  value       = local.azs
}

output "public_subnet_ids" {
  description = "Public subnet IDs"
  value       = [for s in aws_subnet.public : s.id]
}

output "private_subnet_ids" {
  description = "Private subnet IDs"
  value       = [for s in aws_subnet.private : s.id]
}

output "public_route_table_id" {
  description = "Public route table ID"
  value       = aws_route_table.public.id
}

output "private_route_table_ids" {
  description = "List of private route table IDs (one per AZ)"
  value       = [for rt in aws_route_table.private : rt.id]
}

output "nat_gateway_ids" {
  description = "NAT gateway IDs"
  value       = [for ngw in aws_nat_gateway.this : ngw.id]
}
```

**Usage Example (Dev - Single NAT):**

```hcl
module "vpc" {
  source = "../../../modules/vpc_baseline"

  name                 = "dnx-dev-vpc-main"
  vpc_cidr             = "10.10.0.0/16"
  az_count             = 2
  public_subnet_cidrs  = ["10.10.0.0/20", "10.10.16.0/20"]
  private_subnet_cidrs = ["10.10.32.0/20", "10.10.48.0/20"]

  enable_nat_gateway = true
  nat_gateway_per_az = false  # Single NAT in first public subnet
}
```

**Usage Example (Prod - Per-AZ NAT for HA):**

```hcl
module "vpc" {
  source = "../../../modules/vpc_baseline"

  name                 = "dnx-prod-vpc-main"
  vpc_cidr             = "10.20.0.0/16"
  az_count             = 2
  public_subnet_cidrs  = ["10.20.0.0/20", "10.20.16.0/20"]
  private_subnet_cidrs = ["10.20.32.0/20", "10.20.48.0/20"]

  enable_nat_gateway = true
  nat_gateway_per_az = true  # One NAT per AZ for HA
}
```

**NAT Gateway Configuration:**

| Scenario | `enable_nat_gateway` | `nat_gateway_per_az` | Result |
| ---------- | --------------------- | ---------------------- | -------- |
| No outbound internet | `false` | N/A | 0 NAT gateways |
| Cost-optimized (dev) | `true` | `false` | 1 shared NAT in AZ-1 |
| HA enabled (prod) | `true` | `true` | 1 NAT per AZ |

---

### 4. vpc_endpoints_gateway

**Location:** [modules/vpc_endpoints_gateway](vpc_endpoints_gateway/)

**Purpose:** Creates gateway VPC endpoints for S3 and DynamoDB to enable private service access without internet egress.

**Resources Created:**

| Resource | Service | Type | Configuration |
| ---------- | --------- | ------ | ---------------- |
| **VPC Endpoint** | S3 | Gateway | • Routes: all private RTs<br>• Prefix lists auto-updated |
| **VPC Endpoint** | DynamoDB | Gateway | • Routes: all private RTs<br>• Prefix lists auto-updated |

**Variables:**

```hcl
variable "vpc_id" {
  description = "Target VPC ID."
  type        = string
}

variable "aws_region" {
  description = "AWS region (used to build service names)."
  type        = string
  # Example: "us-east-1"
}

variable "route_table_ids" {
  description = "Route table IDs to associate with the gateway endpoints (typically private RTs)."
  type        = list(string)
  # Example: ["rtb-xxxxx", "rtb-yyyyy"]
}

variable "name" {
  description = "Base name for endpoint resources."
  type        = string
  # Example: "dnx-dev-vpce"
}
```

**Outputs:**

```hcl
output "s3_endpoint_id" {
  description = "S3 gateway endpoint ID"
  value       = aws_vpc_endpoint.s3.id
}

output "dynamodb_endpoint_id" {
  description = "DynamoDB gateway endpoint ID"
  value       = aws_vpc_endpoint.dynamodb.id
}
```

**Usage Example:**

```hcl
module "gateway_endpoints" {
  source = "../../../modules/vpc_endpoints_gateway"

  aws_region      = "us-east-1"
  vpc_id          = aws_vpc.vpc_main.id
  route_table_ids = aws_vpc.vpc_main.private_route_table_ids
  name            = "dnx-dev-vpce"
}
```

**Benefits:**

- ✅ Private S3/DynamoDB access without internet gateway traversal
- ✅ Reduced NAT gateway egress costs
- ✅ Improved latency for Terraform state access
- ✅ Network isolation for data operations

---

### 5. network_security_baseline

**Location:** [modules/network_security_baseline](network_security_baseline/)

**Purpose:** Creates baseline security groups for application workloads, Kafka, and RDS with default-deny posture.

**Resources Created:**

| Security Group | Inbound Rules | Outbound Rules |
| --- | --- | --- |
| **App SG** | • App-to-app (all traffic)<br>• Self-communication allowed | • All traffic to 0.0.0.0/0 |
| **Kafka SG** | • TCP 9092 from App SG<br>• Kafka-to-Kafka (cluster) | • All traffic to 0.0.0.0/0 |
| **RDS SG** | • TCP 5432 from App SG | • All traffic to 0.0.0.0/0 |

**Variables:**

```hcl
variable "name_prefix" {
  description = "Prefix for resource names (e.g., dnx-dev)."
  type        = string
}

variable "vpc_id" {
  description = "VPC ID where security groups will be created."
  type        = string
}

variable "kafka_port" {
  description = "Kafka broker port."
  type        = number
  default     = 9092
}

variable "postgres_port" {
  description = "PostgreSQL port."
  type        = number
  default     = 5432
}
```

**Outputs:**

```hcl
output "sg_app_id" {
  description = "Application security group ID"
  value       = aws_security_group.app.id
}

output "sg_kafka_id" {
  description = "Kafka security group ID"
  value       = aws_security_group.kafka.id
}

output "sg_rds_id" {
  description = "RDS/PostgreSQL security group ID"
  value       = aws_security_group.rds.id
}
```

**Usage Example:**

```hcl
module "sg" {
  source      = "../../../modules/network_security_baseline"
  name_prefix = "dnx-dev"
  vpc_id      = aws_vpc.vpc_main.id

  kafka_port    = 9092
  postgres_port = 5432
}
```

**Network Architecture:**

```text
┌─────────────────────────────┐
│   Internet (0.0.0.0/0)      │
└──────────────┬──────────────┘
               │
        ┌──────▼────────┐
        │  ALB (future)  │  (allows ingress 80/443)
        └──────┬────────┘
               │
        ┌──────▼────────────────┐
        │  App Layer SG         │  
        │  (default-deny)       │
        └──────┬────────────────┘
               │
        ┌──────┴────────────────┬──────────────┐
        │                       │              │
   ┌────▼────┐          ┌──────▼────┐   ┌────▼────┐
   │ Kafka   │          │   RDS     │   │External │
   │   SG    │          │    SG     │   │ Services│
   └─────────┘          └───────────┘   └─────────┘
```

**Security Posture:**

- ✅ Default-deny (implicit block for all inbound except listed rules)
- ✅ App-to-database routing enforcement
- ✅ Service isolation (Kafka ≠ RDS)
- ✅ Extensible for future layers (ALB, cache, etc.)

---

### 6. eventbridge_to_sns_alerts

**Location:** [modules/eventbridge_to_sns_alerts](eventbridge_to_sns_alerts/)

**Purpose:** Creates a single EventBridge rule and SNS target to route filtered events to the guardrails SNS topic.

**Resources Created:**

| Resource | Name Pattern | Configuration |
| ---------- | -------------- | ---------------- |
| **EventBridge Rule** | `${var.name}` | • Event pattern JSON<br>• Optional description<br>• Tagging supported |
| **EventBridge Target** | `sns` | • Target: SNS topic ARN |

**Variables:**

```hcl
variable "name" {
  description = "Base name for the EventBridge rule/target (e.g., dnx-dev-securityhub-findings)"
  type        = string
}

variable "description" {
  description = "Description for the EventBridge rule"
  type        = string
  default     = null
}

variable "event_pattern" {
  description = "EventBridge event pattern as a JSON string"
  type        = string
}

variable "sns_topic_arn" {
  description = "SNS topic ARN to publish matched events"
  type        = string
}

variable "tags" {
  description = "Tags to apply to resources that support tagging"
  type        = map(string)
  default     = {}
}
```

**Outputs:**

```hcl
output "event_rule_arn" {
  description = "ARN of the created EventBridge rule"
  value       = aws_cloudwatch_event_rule.this.arn
}

output "event_rule_name" {
  description = "Name of the created EventBridge rule"
  value       = aws_cloudwatch_event_rule.this.name
}
```

**Usage Example:**

```hcl
module "securityhub_findings_to_sns" {
  source = "../../../modules/eventbridge_to_sns_alerts"

  name          = "dnx-dev-securityhub-findings"
  description   = "Security Hub findings (>= MEDIUM) -> SNS alerts"
  event_pattern = local.securityhub_event_pattern
  sns_topic_arn = local.alerts_sns_topic_arn
  tags          = local.tags
}
```

---

## Module Dependencies

```text
backend_state
    │
    ├─→ github_oidc_roles
    │
    └─→ vpc_baseline
            │
            ├─→ vpc_endpoints_gateway
            ├─→ network_security_baseline
            └─→ 30-observability (external)

eventbridge_to_sns_alerts
  └─→ 33-security-findings (external)
```

`github_oidc_roles` creates the CodeBuild trigger role only when `role_name_codebuild_trigger` is supplied. Plan roles are only created when their respective name variables are non-empty.

---

## Common Usage Patterns

### Pattern 1: Dev Account Bootstrap

```hcl
# 00-backend
module "backend_state" {
  source = "../../../modules/backend_state"
  bucket_name         = "dnx-dev-tfstate-959038055737-us-east-1"
  dynamodb_table_name = "dnx-dev-tflock-us-east-1"
  kms_alias_name      = "dnx-dev-tfstate-us-east-1"
  force_destroy       = false
}

# 10-identity
module "github_oidc" {
  source = "../../../modules/github_oidc_roles"
  aws_account_id       = "959038055737"
  github_org           = "deal-nexa"
  foundations_repo     = "dealnexa-infra-foundations"
  apps_repos           = ["repo1", "repo2", "repo3"]
  is_prod              = false
  role_name_foundations = "dnx-dev-gha-oidc-foundations-apply"
  role_name_apps       = "dnx-dev-gha-oidc-apps-apply"
  role_name_foundations_plan = "dnx-dev-gha-oidc-foundations-plan"
  role_name_apps_plan  = "dnx-dev-gha-oidc-apps-plan"
  iam_role_prefixes_allowed = ["dnx-", "meracq-"]
}

# 20-networking
module "vpc" {
  source = "../../../modules/vpc_baseline"
  name                 = "dnx-dev-vpc-main"
  vpc_cidr             = "10.10.0.0/16"
  az_count             = 2
  public_subnet_cidrs  = ["10.10.0.0/20", "10.10.16.0/20"]
  private_subnet_cidrs = ["10.10.32.0/20", "10.10.48.0/20"]
  enable_nat_gateway   = true
  nat_gateway_per_az   = false  # Dev: shared NAT
}

# 21-vpc-endpoints
module "gateway_endpoints" {
  source = "../../../modules/vpc_endpoints_gateway"
  aws_region      = "us-east-1"
  vpc_id          = module.vpc.vpc_id
  route_table_ids = module.vpc.private_route_table_ids
  name            = "dnx-dev-vpce"
}

# 22-network-security
module "sg" {
  source      = "../../../modules/network_security_baseline"
  name_prefix = "dnx-dev"
  vpc_id      = module.vpc.vpc_id
  kafka_port  = 9092
  postgres_port = 5432
}
```

### Pattern 2: Prod Account with HA

```hcl
# Same as dev, but:

# 20-networking
module "vpc" {
  source = "../../../modules/vpc_baseline"
  name                 = "dnx-prod-vpc-main"
  vpc_cidr             = "10.20.0.0/16"
  az_count             = 2
  public_subnet_cidrs  = ["10.20.0.0/20", "10.20.16.0/20"]
  private_subnet_cidrs = ["10.20.32.0/20", "10.20.48.0/20"]
  enable_nat_gateway   = true
  nat_gateway_per_az   = true  # Prod: per-AZ NAT for HA
}

# 10-identity
module "github_oidc" {
  # ... (same as dev, but is_prod = true)
  is_prod = true
  prod_branch_patterns = ["master"]
}
```

---

## Module Design Principles

1. **Single Responsibility:** Each module addresses one logical concern
2. **Explicit Dependencies:** No implicit backend/remote state queries (except where documented)
3. **Minimal Outputs:** Only export values needed by consumers
4. **Flexible Variables:** Support both dev and prod configurations without forking
5. **Security First:** Default-deny postures, encryption, least-privilege IAM
6. **Naming Convention:** Consistent naming scheme using `name` or `name_prefix` variables
7. **No Tagging Within:** Tags are applied at stack level, not within modules (allows flexibility)

---

## Validation & Testing

### Module Validation

```bash
# Format check
terraform fmt -check -recursive modules/

# Syntax validation
cd modules/<module_name> && terraform validate

# Plan dry-run (with sample tfvars)
terraform plan -var-file="../../env/dev.tfvars"
```

### Pre-Deployment

- [ ] All modules formatted with `terraform fmt`
- [ ] All modules pass `terraform validate`
- [ ] Module outputs referenced in stacks match actual output definitions
- [ ] No hardcoded account IDs or region names (use variables)
- [ ] Security groups validated for port ranges and source/destination

---

## Troubleshooting

**Common Issues:**

| Issue | Cause | Resolution |
| ------- | ------- | ------------ |
| S3 bucket already exists | Bucket names are globally unique | Use new bucket name with timestamp or unique suffix |
| OIDC provider already exists | Per-account limit (1 provider per thumbprint) | Delete existing or use existing provider ARN |
| Subnet CIDR conflicts | Public/private subnet lists length ≠ `az_count` | Verify list lengths match `az_count` |
| NAT Gateway in wrong AZ | `nat_gateway_per_az=false` but expected per-AZ | Set `nat_gateway_per_az=true` for per-AZ NAT |
| VPC endpoints not routing traffic | Private route tables not associated | Verify `route_table_ids` includes all private RTs |

---

## Future Enhancements

| Enhancement | Module | Status |
| ------------- | -------- | -------- |
| Interface VPC endpoints | vpc_endpoints_gateway | Planned |
| VPC Flow Logs integration | vpc_baseline | External (30-observability) |
| Transit Gateway support | vpc_baseline | Planned for multi-region |

---

## Support & Documentation

- **Module READMEs:** See individual module directories
- **Account Documentation:** See [../accounts/dev/README.md](../accounts/dev/README.md) and [../accounts/prod/README.md](../accounts/prod/README.md)
- **Foundations Baseline:** See [../../FOUNDATIONS_BASELINE.md](../../FOUNDATIONS_BASELINE.md)

---

**Last Updated:** 2026-03-02
