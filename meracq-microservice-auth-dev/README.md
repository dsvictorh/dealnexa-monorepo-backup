# Meracq Microservice Auth

This repository stores the source code for the Merge & Acquisitions platform Microservice Auth.

## Development Prerequisites
- Docker Desktop
- .NET 10.0 SDK

## Development Setup
1. Restore solution projects.
2. Build solution projects.
3. Copy .env.example variables to local .env file and set ```GLOBAL_REGISTRY_ROOT``` to simulation folder.
4. Run ```docker compose up -d --build``` to run the rest of the necessary project containers.