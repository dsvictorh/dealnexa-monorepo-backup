# Meracq Monolith DB

This repository stores the migration utilities and migrations registry for the Merge & Acquisitions platform monolith database.

## Development Prerequisites

- **Node.js (v24+)**
- **Docker Desktop**

## Development Setup

All commands below should be run from the root base directory of this project.

1. Copy `.env.example` to `.env` and set the variable values appropriately for your local environment.
2. Run `npm install` to restore project packages.
3. Run `docker compose -f docker-compose.utility.yml up -d` to set up local postgres. Docker Compose creates the `meracq` database automatically.
4. Connect to the postgres instance with your client of choice. Get the user and password values from the `docker-compose.utility.yml` file.
5. Run `npm run migrate:up` to apply all migrations and bring the database schema up to date.

### Utility DB Scripts

This folder is used for scripts to execute in the local utility database for development. Add any that are required.

## Usage

### Basic commands

```sh
# Use flag -h or --help for details
npm run migrate:create -- -h
npm run migrate:up -- -h
npm run migrate:down -- -h
```

### Create a New Migration

```sh
npm run migrate:create <name> <tag>

# Examples:
npm run migrate:create create-users-table 1.0
npm run migrate:create add-email-index 1.0
npm run migrate:create alter-users-add-status 2.0

# For JavaScript migrations without an SQL file:
npm run migrate:create add-seed-data 1.0 -- --js
```

### Run Migrations Up

```sh
# Run all pending migrations
npm run migrate:up

# Run all pending migrations up to the specified migration
npm run migrate:up <name>

# Run all pending migrations using the production configuration to override the default one
npm run migrate:up -- --env production
```

### Rollback Migrations Down

```bash
# Rollback the last migration
npm run migrate:down

# Rollback migrations up to the specific count
npm run migrate:down <count>

# Rollback the last migration using the production configuration to override the default one
npm run migrate:down -- --env production
```

## CI/CD

Migrations are applied automatically on push to the main branches via GitHub Actions and AWS CodeBuild. See [README-CICD.md](README-CICD.md) for a full description of the pipeline, the GitHub Actions workflows, the CodeBuild buildspec, and the Terraform stack that provisions the infrastructure.
