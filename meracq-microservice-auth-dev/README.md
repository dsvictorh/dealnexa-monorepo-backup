# Meracq Microservice Auth

This repository stores the source code for the Merge & Acquisitions platform Microservice Auth.

## Development Prerequisites
- Docker Desktop
- .NET 10.0 SDK

## Development Setup
1. Set `GITHUB_DN_USERNAME` and `GITHUB_DN_TOKEN` in your OS's enviroment variables with the [appropriate values by setting your PAT](https://deal-nexa.atlassian.net/wiki/spaces/OPS/pages/29753347/Private+Packages+Guidelines#GitHub-Personal-Access-Token-(PAT)). 
2. Restore solution projects.
3. Build solution projects.
4. Copy .env.example variables to local .env file, set all the appropriate values and set `GLOBAL_REGISTRY_ROOT` to the root folder of your `meracq-microservice-api-gateway` project local repository.
5. Run composers to create containers.

## Composers
- **docker-compose.yml**: This composer sets up the auth microservice to run in a kafka event broker ecosystem. Run  as is for local development and deployments.

### Local development compose commands
```sh
# Run to create the auth microservice
docker compose up -d --build 
```