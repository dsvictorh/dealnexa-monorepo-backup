# DealNexa Topic Manager

This repository includes source code for the Topic Manager tool to configure DealNexa's event broker topic and schema registry.

## Development Prerequisites
- Docker Desktop
- .NET 10.0 SDK


## Development Setup
1. Set ```GITHUB_DN_USERNAME``` and ```GITHUB_DN_TOKEN``` in your OS's enviroment variables with the [appropriate values by setting your PAT](https://deal-nexa.atlassian.net/wiki/spaces/OPS/pages/29753347/Private+Packages+Guidelines#GitHub-Personal-Access-Token-(PAT)).
2. Restore solution projects.
3. Build solution projects.
4. Create a **.env** file by copying from **.env.example** and set the desired values for containers to work.
5. Create **schema.registry.json**, **topic.registry.json** and **topic.trashbin.json** files by copying from all the respective **.example.json** files.
6. Run composers to create containers.

## Composers
- **docker-compose.utility.yml**: This utility composer shows an example setup of the the Topic Manager tool in deployed enviroments. Run as is for local development.

### Local development compose commands
```sh
docker compose up -f docker-compose.utility.yml -d --build 
```

## Environment Variables
This repository **defines the usage** of the following *GLOBAL_* prefixed environment variables to be used by other composers related to the event broker ecosystem:
- GLOBAL_REGISTRY_ROOT
- GLOBAL_SCHEMA_REGISTRY_FILE
- GLOBAL_TOPIC_REGISTRY_FILE
- GLOBAL_TOPIC_TRASHBIN_FILE

It also **defines the usage** of the following environment variables to by used by other composers that set their own topic manager tool:
- RECREATE_MODE
- RECREATE_MODE_RETRIES

This project does not directly use the schema registry in ```GLOBAL_SCHEMA_REGISTRY_FILE```. The schema enforcement resides in the [Topic SDK](https://github.com/deal-nexa/dealnexa-net-sdk-topic/pkgs/nuget/DealNexa.Net.Sdk.Topic.Client) and the applications create apps based on it, however the topic manager serves as a central configuration repository which is why all JSON config files related to structure on the event broker ecosystem should be stored and defined here.

This repository **implements the usage** of the following *GLOBAL_* prefixed environment variables:
- GLOBAL_NETWORK
- GLOBAL_KAFKA_NODES_NAME
- GLOBAL_KAFKA_NODES_COUNT
- GLOBAL_KAFKA_NODES_LISTENER_PORT


