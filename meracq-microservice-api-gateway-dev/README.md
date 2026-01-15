# Meracq Microservice API Gateway

This repository stores the source code for the Merge & Acquisitions platform Microservice API Gateway.

## Development Prerequisites
- Docker Desktop
- .NET 10.0 SDK

## Development Setup
1. Restore solution projects.
2. Build solution projects.
3. Create folder to simulate remote repository of registry files.
4. Copy all ```.registry.json``` files to this folder.
5. Modify registry values as required for your development configurations.
6. Copy .env.example variables to local .env file and set ```GLOBAL_REGISTRY_ROOT``` to simulation folder.
7. Run ```dotnet dev-certs https --trust``` to allow development certifications for https.
8. Run ```docker compose -f docker-compose.utility.yml up -d``` to start the kafka nodes and create the network first.
9. Run ```docker compose up -d --build``` to run the rest of the necessary project containers.