# Meracq Microservice API Gateway

This repository stores the source code for the Merge & Acquisitions platform Microservice API Gateway.

## Development Prerequisites
- Docker Desktop
- .NET 10.0 SDK

## Development Setup
1. Set `GITHUB_DN_USERNAME` and `GITHUB_DN_TOKEN` in your OS's enviroment variables with the [appropriate values by setting your PAT](https://deal-nexa.atlassian.net/wiki/spaces/OPS/pages/29753347/Private+Packages+Guidelines#GitHub-Personal-Access-Token-(PAT)). 
2. If you haven't already logged in to DealNexa's docker artifactory execute the following command: `echo GITHUB_PAT_HERE | docker login ghcr.io -u GITHUB_USER_HERE --password-stdin`
3. Restore solution projects.
4. Build solution projects.
5. Copy `.env.example` variables to local `.env` file, set all the appropriate values and set `GLOBAL_REGISTRY_ROOT` to the root folder of this project.
6. Run composers to create containers.

## Composers
- **docker-compose.utility.yml**: This utility composer shows an example setup of the the Topic Manager tool and kafka nodes for a cluster in deployed enviroments. Run as is for local development.
- **docker-compose.yml**: This composer sets up the api-gateway microservice to run in a kafka event broker ecosystem. Run  as is for local development and deployments.

### Local development compose commands
```sh
# Run to create the container network, the kafka nodes and the topic manager first
docker compose -f docker-compose.utility.yml up -d --build

# Run to create the api-gateway microservice
docker compose up -d --build 
```