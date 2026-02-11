# DealNexa.Net.Sdk.Topic

This repository includes the required utilities to create a fully functional multithread, adaptable kafka event broker using .NET and Docker.

This repository is only intended for the SDK library to be developed. Do not add any runable projects that are not meant simply for utility and are meant for releases or deployments.

## Installation

```sh
# DealNexa.Net.Sdk.Topic.Client
dotnet add package DealNexa.Net.Sdk.Topic.Client --source https://nuget.pkg.github.com/deal-nexa/index.json

# DealNexa.Net.Sdk.Topic.Core
dotnet add package DealNexa.Net.Sdk.Topic.Core --source https://nuget.pkg.github.com/deal-nexa/index.json
```

## Development Prerequisites

- Docker Desktop
- .NET 10.0 SDK

## Development Setup

1. Restore solution projects.
2. Build solution projects.
3. Create a **.env** file copying form **.env.example** and set the desired values for containers to work.

**IMPORTANT**: For local development or for deployments on an environment without an already set *KAFKA_CLUSTER_ID* value use the **generate-cluster-id.ps1** script to get a new unique ID and set it on your configuration.

**IMPORTANT:** It is not recommended that this value changes, it can even be catastrofic for your logs and operations as well as prevent the nodes from starting if you ever do. **STORE IT SAFELY AND KEEP THIS VALUE BACKED UP**. If you need to reset you must whipe the logs from the container volumes or it will fail. Changing the ID however will prevent you from recovering logs from tiered storage although it will not cause a fatal error.

## Environment Variables

This repository **defines the usage** of the following *GLOBAL_* prefixed environment variables to be used by composers extending the **docker-compose.kafka.extension.yml** file and other composers related to the event broker ecosystem:

- GLOBAL_NETWORK
- GLOBAL_KAFKA_NODES_NAME
- GLOBAL_KAFKA_NODES_COUNT
- GLOBAL_KAFKA_NODES_LISTENER_PORT

It also **defines the usage** the following environment variables to be user by composers extending the **docker-compose.kafka.extension.yml** file to set up a cluster with 1 or more nodes:

- KAFKA_NODES_VOTER_PORT
- KAFKA_CONTROLLER_QUORUM_ELECTION_TIMEOUT_MS
- KAFKA_CONTROLLER_QUORUM_FETCH_TIMEOUT_MS
- KAFKA_CONTROLLER_QUORUM_RETRY_BACKOFF_MS
- KAFKA_CLUSTER_ID
- KAFKA_AUTO_CREATE_TOPICS_ENABLE

This repository **implements the usage** of the following *GLOBAL_* prefixed environment variables:

- GLOBAL_SCHEMA_REGISTRY_FILE
- GLOBAL_TOPIC_REGISTRY_FILE
- GLOBAL_TOPIC_TRASHBIN_FILE

It also **implements the usage** of the following environment variables on its utility composers to show an example on how an ecosystem using this SDK is built:

- RECREATE_MODE
- RECREATE_MODE_RETRIES


## Composers

- **docker-compose.kafka.extensions.yml**: This container is intended to be extended by the kafka nodes you want to deploy in your event orchestration environment. Copy this file into your own project and set up accordingly to implement your kafka nodes. Additionally you can simply copy the values and create your own setup although it is recommended
you use the file a base always, which also helps with dynamic nodes within CI/CD pipelines.

- **docker-compose.utility.yml**: This container shows an example on how to extend the kafka extension in a real scenario for either 1 or multiple containers as well as the topic manager tool. It can also be used as is to create a local container for development and testing.  

### Local development compose commands

```sh
# Run single node mode
docker compose -f  .\docker-compose.utility.yml up -d kafka-node-single 
```  

```sh
# Run multi node mode
docker compose -f  .\docker-compose.utility.yml up -d kafka-node-1 kafka-node-2
```

To run multi node locally with the utility composers ensure .env file sets *GLOBAL_KAFKA_NODES_COUNT* to 2. This reflects the amount of nodes and always needs to match the amount of kafka containers running with the same sequence number.
