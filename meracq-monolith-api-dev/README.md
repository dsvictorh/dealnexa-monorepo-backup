# Meracq Monolith API

ASP.NET Core Web API for the Meracq M&A platform. Handles deals, organizations, members, and related domain operations.

## Development Prerequisites

- .NET 10.0 SDK
- Meracq database running locally via the [meracq-monolith-db](../meracq-monolith-db) project.

## Development Setup

1. Set `GITHUB_DN_USERNAME` and `GITHUB_DN_TOKEN` in your OS's enviroment variables with the [appropriate values by setting your PAT](https://deal-nexa.atlassian.net/wiki/spaces/OPS/pages/29753347/Private+Packages+Guidelines#GitHub-Personal-Access-Token-(PAT)).
2. If you haven't already logged in to DealNexa's docker artifactory execute the following command: `echo GITHUB_PAT_HERE | docker login ghcr.io -u GITHUB_USER_HERE --password-stdin`
3. Restore solution projects.
4. Build solution projects.
5. Set 'WebAPI' project as startup project.

## Update Entities

Run the generation script after any database schema changes:

```powershell
.\DataLayer\Scripts\GenerateDB.ps1
```

## Local Docker deployment (optional)

To run this project Docker is optional and intended for local testing only. See [DOCKER.md](DOCKER.md) for details.
