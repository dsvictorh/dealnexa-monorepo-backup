# Docker (Optional — Containerized Local Testing)

Docker is an **optional** tool for local development testing only. Running the API directly with `dotnet run` is the preferred approach for development — see the main [README](../README.md) for standard setup.

## Development Setup

1. Set `GITHUB_DN_USERNAME` and `GITHUB_DN_TOKEN` in your OS's enviroment variables with the [appropriate values by setting your PAT](https://deal-nexa.atlassian.net/wiki/spaces/OPS/pages/29753347/Private+Packages+Guidelines#GitHub-Personal-Access-Token-(PAT)).
2. If you haven't already logged in to DealNexa's docker artifactory execute the following command: `echo GITHUB_PAT_HERE | docker login ghcr.io -u GITHUB_USER_HERE --password-stdin`
3. Copy `.env.example` variables to local `.env` file, set all the appropriate and set `GLOBAL_REGISTRY_ROOT` to the root folder of this project.
4. Run composers to create containers.

## Composers

- **docker-compose.utility.yml**: This composer sets up the monolith-api to run as a standalone container. Run as is for local development and deployments.

### Local development compose commands

```sh
# Run to create the monolith-api standalone container
docker compose -f docker-compose.utility.yml up -d --build
```
