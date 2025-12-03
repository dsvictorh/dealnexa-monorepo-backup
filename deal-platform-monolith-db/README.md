# Deal Nexa DB

Database migration management system for DealNexa monolith application. Built on top of `db-migrate` for PostgreSQL.

## 📋 Prerequisites

- Node.js (v14+)
- Docker Desktop (for local PostgreSQL)
- PostgreSQL client (optional, for manual queries)

## 🚀 Quick Start

### 1. Install Dependencies
```bash
npm install
```

### 2. Setup Local Database
```bash
docker-compose up -d
```

This starts a PostgreSQL database with PostGIS extension on `localhost:5432`

## 📦 Usage

### Create a New Migration

```bash
# Using npm scripts
npm run migrate:create <name> <version>

# Examples:
npm run migrate:create create-users-table 1.0.0
npm run migrate:create add-email-index 1.0.1
npm run migrate:create alter-users-add-status 2.0.0

# For JavaScript migrations instead of SQL:
npm run migrate:create add-seed-data 1.0.0 -- --js
```

This creates two files:
- `migrations/XXXXXXXX-vX-name-up.sql` - Forward migration
- `migrations/XXXXXXXX-vX-name-down.sql` - Rollback migration

### Run Migrations (Up)

```bash
# Run all pending migrations on local
npm run migrate:up

# Run migrations on production environment  
npm run migrate:up -- --env production
```

### Rollback Migrations (Down)

```bash
# Rollback the last migration on local
npm run migrate:down

# Rollback on production environment
npm run migrate:down -- --env production
```

