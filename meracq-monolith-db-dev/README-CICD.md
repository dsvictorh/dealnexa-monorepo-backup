# CI/CD Pipeline

Database migrations are applied automatically when changes are merged to the main branches. The pipeline is composed of three layers: **GitHub Actions** (trigger & orchestration), **AWS CodeBuild** (execution inside the VPC), and **Terraform** (infrastructure provisioning).

---

## Overview

```text
GitHub push / PR merge
        │
        ▼
GitHub Actions workflow
  ├─ Assumes GHA OIDC role via aws-actions/configure-aws-credentials
  ├─ Starts a CodeBuild build, passing the exact commit SHA
  ├─ Polls until the build reaches a terminal state
  └─ Reports result + CodeBuild console URL to the job Summary
        │
        ▼
AWS CodeBuild (runs inside VPC — private subnets, app security group)
  ├─ Checks out the exact SHA from GitHub via CodeConnections
  ├─ Resolves the RDS endpoint via aws rds describe-db-instances
  ├─ Fetches DB admin credentials from AWS Secrets Manager
  ├─ Fetches app user credentials from AWS Secrets Manager (when DB_APP_SECRET_NAME is set)
  └─ Runs: npm run migrate:up -- --env $DB_MIGRATE_ENV
        │
        ▼
Amazon RDS (PostgreSQL) — reachable only from within the VPC
```

---

## GitHub Actions Workflows

Both workflows live in `.github/workflows/` and follow the same structure. They differ only in the target environment, account, and branch triggers.

### `db-migrate-codebuild-dev.yml`

| Property          | Value                                                        |
| ----------------- | ------------------------------------------------------------ |
| Triggers          | Push to `dev`, `release/**`, `features/**` on relevant paths |
| AWS account       | `959038055737` (dev)                                         |
| OIDC role         | `dnx-dev-gha-oidc-apps-apply`                                |
| CodeBuild project | `dnx-dev-meracq-meracq-monolith-db-migrations`               |
| GHA environment   | _(none — no approval gate)_                                  |

### `db-migrate-codebuild-prod.yml`

| Property          | Value                                           |
| ----------------- | ----------------------------------------------- |
| Triggers          | Push to `master` on relevant paths              |
| AWS account       | `077437902091` (prod)                           |
| OIDC role         | `dnx-prod-gha-oidc-apps-apply`                  |
| CodeBuild project | `dnx-prod-meracq-meracq-monolith-db-migrations` |
| GHA environment   | `prod` (requires manual approval)               |

### Relevant path triggers

Both workflows only run when one of the following paths changes:

```text
migrations/**
scripts/**
infra/codebuild/**
.github/workflows/db-migrate-codebuild-{dev,prod}.yml
package.json
package-lock.json
```

### What the workflow does

1. **Authenticates** to AWS using GitHub OIDC (no long-lived credentials stored in GitHub).
2. **Starts** a CodeBuild build, passing `--source-version <sha>` so CodeBuild checks out the exact same commit that triggered the workflow.
3. **Polls** `aws codebuild batch-get-builds` every 20 seconds until the build reaches a terminal state (`SUCCEEDED`, `FAILED`, `FAULT`, `STOPPED`, or `TIMED_OUT`).
4. **Writes a job Summary** (visible in the GitHub Actions Summary tab) with the commit SHA, final status, and a direct link to the CodeBuild console run.
5. **Fails the workflow** if the build did not succeed.

**Concurrency:** each workflow uses a `concurrency` group scoped to its `github.ref` with `cancel-in-progress: false`. This prevents two migration runs from executing in parallel on the same branch. A running migration is never cancelled.

---

## AWS CodeBuild (`infra/codebuild/buildspec.migrations.yml`)

The buildspec uses the `public.ecr.aws/docker/library/node:24` image. It does not rely on a CodeBuild managed runtime — everything needed is either already in the image or installed during the `install` phase.

### `install`

- Installs **AWS CLI v2** from the official distribution (the `node:24` image ships only Node.js).
- Logs Node.js and npm versions for audit.

### `pre_build`

- Logs the **resolved Git SHA** (`$CODEBUILD_RESOLVED_SOURCE_VERSION`) — confirms which commit is being built.
- Runs `npm ci` using the committed `package-lock.json` for a reproducible install.
- Resolves the **RDS endpoint** dynamically from the instance identifier via `aws rds describe-db-instances`.
- Fetches **DB admin credentials** (username + password) from AWS Secrets Manager. The secret is a JSON object; the values are extracted using Node.js to avoid a Python/jq dependency.
- Conditionally fetches **app user credentials** (`DB_APP_USERNAME` / `DB_APP_PASSWORD`) from the secret named by `DB_APP_SECRET_NAME`. This step is skipped if `DB_APP_SECRET_NAME` is empty — migrations that require these vars will fail gracefully with an explicit error rather than silently using wrong credentials.

### `build`

```sh
npm run migrate:up -- --env "$DB_MIGRATE_ENV"
```

Runs all pending migrations against the target environment using `db-migrate`. The `DB_MIGRATE_ENV` variable (`development` or `production`) selects the corresponding block from `database.json`.

### `post_build`

Echoes a completion summary with environment, SHA, and `CODEBUILD_BUILD_SUCCEEDING` (built-in CodeBuild variable: `1` = all prior phases succeeded, `0` = at least one failed). This phase runs even when `build` fails, making the outcome always visible in CloudWatch Logs.

### Environment variables

Variables set at the **project level** (via Terraform — differ per environment):

| Variable             | Source        | Description                                                                   |
| -------------------- | ------------- | ----------------------------------------------------------------------------- |
| `AWS_REGION`         | Terraform var | AWS region (`us-east-1`)                                                      |
| `DB_INSTANCE_ID`     | Terraform var | RDS instance identifier                                                       |
| `DB_SECRET_NAME`     | Terraform var | Secrets Manager secret name for DB admin credentials                          |
| `DB_APP_SECRET_NAME` | Terraform var | Secrets Manager secret name for app user credentials (owned by the app stack) |
| `DB_MIGRATE_ENV`     | Terraform var | `db-migrate` environment key (`development` / `production`)                   |

Variables set in the **buildspec** (static, same across environments):

| Variable                 | Value      | Description                                      |
| ------------------------ | ---------- | ------------------------------------------------ |
| `DB_DRIVER`              | `postgres` | db-migrate driver                                |
| `DB_PORT`                | `5432`     | PostgreSQL port                                  |
| `DB_DATABASE`            | `meracq`   | Target database name                             |
| `DB_MULTIPLE_STATEMENTS` | `true`     | Allow multiple SQL statements per migration file |

---

## Terraform Stack (`infra/terraform/stacks/global`)

This stack provisions all AWS infrastructure required to run migrations. It is applied per environment (`dev`, `prod`) using the corresponding `environments/{env}/terraform.tfvars`.

The stack is applied automatically by the `infra-terraform-{dev,prod}-global-{plan,apply}` workflows whenever files under `infra/terraform/stacks/global/**` change.

### Resources provisioned

#### CodeBuild project (`aws_codebuild_project`)

- **Source:** GitHub repository via CodeConnections (GitHub App), cloning the exact SHA passed by GHA. `report_build_status = true` posts a commit status (pending / success / failure) directly to GitHub for every build.
- **VPC config:** runs in private subnets using the app security group — the only way to reach the RDS instance without opening public access.
- **Image:** `public.ecr.aws/docker/library/node:24` (ECR Public — no auth required from CodeBuild).
- **Build timeout:** 30 minutes.
- **Logs:** CloudWatch Logs (see below).

#### IAM role for CodeBuild (`aws_iam_role.codebuild_migrations`)

Least-privilege role assumed by the CodeBuild service. Grants:

| Permission                                                                       | Scope                                    | Purpose                                                                                 |
| -------------------------------------------------------------------------------- | ---------------------------------------- | --------------------------------------------------------------------------------------- |
| `logs:CreateLogStream`, `logs:PutLogEvents`                                      | Specific log group                       | Write build logs to CloudWatch                                                          |
| `logs:CreateLogGroup`                                                            | `*`                                      | Required by CodeBuild SDK internals                                                     |
| `secretsmanager:GetSecretValue`, `DescribeSecret`                                | Specific secret ARN(s)                   | Fetch DB admin credentials; fetch app user credentials when `DB_APP_SECRET_NAME` is set |
| `rds:DescribeDBInstances`                                                        | `*`                                      | Resolve RDS endpoint from instance identifier                                           |
| `ec2:CreateNetworkInterface`, `ec2:DeleteNetworkInterface`, and describe actions | `*`                                      | Required for VPC-attached CodeBuild builds                                              |
| `ec2:CreateNetworkInterfacePermission`                                           | Network interfaces in the account/region | Scoped to `ec2:AuthorizedService = codebuild.amazonaws.com`                             |
| `codestar-connections:UseConnection`                                             | Specific connection ARN                  | Pull source code from GitHub                                                            |

#### IAM inline policy on the GHA OIDC role

Grants `codestar-connections:UseConnection` to the GitHub Actions OIDC role that runs this Terraform stack. Required because Terraform calls the CodeBuild `CreateProject` API on behalf of that role, and AWS validates connection access at project creation time.

#### CloudWatch Log Group

Name: `/dnx/{environment}/{app_group}/{service_name}/codebuild/migrations`
Retention: 30 days.

---

## Key Design Decisions

**VPC execution** — CodeBuild runs inside the VPC rather than on the public internet. This is the only way to reach the RDS instance without making the database publicly accessible. It requires CodeBuild to have EC2 network interface permissions and results in slightly longer build startup times (~30–60 s for ENI allocation).

**GitHub App (CodeConnections) instead of OAuth tokens** — The GitHub connection uses the AWS CodeConnections GitHub App rather than personal OAuth tokens. The connection is registered at the account level via `aws_codebuild_source_credential`; no `auth` block is needed inside the `aws_codebuild_project` resource (adding one causes `OAuthProviderException` for OIDC-assumed role sessions).

**Exact SHA pinning** — The GitHub Actions workflow passes `--source-version <sha>` to CodeBuild. This ensures CodeBuild always builds the exact commit that triggered the workflow, regardless of any subsequent pushes during the build window.

**SSL without CA verification** — The `node:24` image does not include the Amazon RDS CA in its trust store. SSL is kept enabled (traffic is encrypted) but `rejectUnauthorized: false` is set in `database.json` for all non-local environments. Within the VPC, network-level trust is established by VPC boundaries and security groups.

**App user secret ownership** — The Secrets Manager secret for the `meracq_api_rw` DB user (`/dnx/{env}/meracq/meracq-monolith-db/postgres/app`) is owned and created by `infra/terraform/stacks/app`, not the `global` stack. The `global` stack looks it up by name via a `data` source solely to grant CodeBuild IAM read access and to pass `DB_APP_SECRET_NAME` to the CodeBuild project.

**Bootstrap order for a new environment:** apply the `app` stack first (creates the secret), then set `db_app_secret_name` in `infra/terraform/stacks/global/environments/{env}/terraform.tfvars` and apply the `global` stack. If `db_app_secret_name` is left empty, the IAM grant and the env var are both omitted — the app user migrations will not run until it is wired up.

---

## Known Limitations

**No guaranteed ordering between Terraform apply and migration workflows** — Both the `infra-terraform-{env}-global-apply` and `db-migrate-codebuild-{env}` workflows can trigger on the same push (e.g. when a PR to `dev` changes both Terraform files and migration files simultaneously). GitHub fires them in parallel with no built-in sequencing. If the migration runs before Terraform apply completes, it may operate against a stale CodeBuild project configuration and fail.

**Recovery:** re-run the migration workflow manually via `workflow_dispatch` once the Terraform apply has finished.

**Long-term fix:** if this race becomes a recurring problem, merge both jobs into a single workflow using `needs:` to enforce Terraform → migrations ordering.
