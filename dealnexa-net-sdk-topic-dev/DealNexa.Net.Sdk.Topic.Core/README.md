# DealNexa.Net.Sdk.Topic.Core

Core components for Kafka topic management, schema registry, event definitions, and topic configuration in .NET applications.

## Overview

`DealNexa.Net.Sdk.Topic.Core` provides foundational components for building Kafka-based messaging systems in .NET applications. This package includes topic registry management with JSON configuration support, schema registry for type-safe event handling, strongly-typed event classes with correlation support, topic configuration with retention and cleanup policies, and serialization constants for consistent JSON handling. It serves as the core foundation for the DealNexa Topic SDK ecosystem.

## Features

-  **Topic Registry**: JSON-based topic registration with schema mapping and configuration management
-  **Schema Registry**: Type-safe schema management with consumer and producer mappings
-  **Event System**: Strongly-typed events with correlation tracking and payload support
-  **Topic Configuration**: Configurable partitions, replication, retention policies, and cleanup strategies
-  **Schema Base Class**: Abstract base for all schema definitions in the system
-  **Constants**: Predefined defaults for topics, events, consumers, and serialization
-  **Trashbin Support**: Track deprecated topics with separate trashbin configuration
-  **Logging Integration**: Built-in Microsoft.Extensions.Logging support for diagnostics

## Installation

```bash
dotnet add package DealNexa.Net.Sdk.Topic.Core
```

## Dependencies

-  **Microsoft.Extensions.Logging.Abstractions**: Logging abstraction layer for diagnostic output

## Configuration

### topics.registry.json

Define your Kafka topics with schemas and configuration:

```json
{
   "user.login": {
      "schema": "userCredentials",
      "partitions": 6,
      "replication": 3,
      "retention": {
         "ms": 604800000,
         "bytes": -1
      },
      "cleanup": {
         "policy": "delete"
      }
   },
   "order.placed": {
      "schema": "orderInfo",
      "partitions": 5,
      "replication": 3,
      "retention": {
         "ms": 2592000000,
         "bytes": -1
      },
      "cleanup": {
         "policy": "delete"
      }
   },
   "notification.sent": {
      "partitions": 1,
      "replication": 3
   }
}
```

### topics.trashbin.json (Optional)

Track deprecated or unused topics:

```json
{
   "legacy.event": {
      "schema": "legacySchema",
      "partitions": 1,
      "replication": 2
   }
}
```

### schema.registry.json

Map schemas to topics for consumers and producers:

```json
{
   "userCredentials": {
      "email": "string",
      "password": "string"
   },
   "gatewayResponse": {
      "statusCode?": "number",
      "success": "bool",
      "messages{}?": {
         "key": "string",
         "value[]": "string"
      },
      "data": "any"
   }
}
```

## Usage

### Loading Topic and Schema Registry 

```csharp
var topicRegistry = new TopicRegistry(
   "path/to/registry-file.json",
   "path/to/trashbin-file.json",
   logger
);

var schemaRegistry = new SchemaRegistry(
   topicRegistry
   "path/to/schema-registry.json", 
   logger
);

// Access registered and trashbin topics
var registeredTopics = topicRegistry.RegisteredTopics;
var trashedTopics = topicRegistry.TopicTrashbin;

// Get all consumers/producers filtered by topic names
var appConsumers = schemaRegistry.GetAppConsumers([ "user.login", "user.register" ]);
var appProducers = schemaRegistry.GetAppProducers([ "gateway.respond", "order.placed" ]);
```

### Defining Custom Schemas

```csharp
public class UserCredentials : Schema
{
    public required string Username { get; set; };
    public required string Email { get; set; };
}

public class GatewayResponse : Schema
{
   public HttpStatusCode? StatusCode { get; set; }
   public required bool Success { get; set; }
   public Dictionary<string, List<string>> Messages { get; set; }
   public object? Data { get; set; }

   public GatewayResponse()
   {
      this.Success = true;
      this.Messages = new Dictionary<string, List<string>>();
   }
}
```

### Creating Events with Correlation

```csharp
// Start a new correlation chain with claims
var userEvent = Event.StartCorrelation(payload, claims, respondToGateway: false);
var correlationId = userEvent.CorrelationId;

// Continue correlation in subsequent events
var orderEvent = Event.ChainCorrelation(correlationId, otherPayload, respondToGateway: true);

// Events without payload
var notificationEvent = Event.StartCorrelation(elevateToSystem: true);
```

### Working with Topic Configuration

```csharp
var topicConfig = new TopicConfig
{
    Schema = "gatewayResponse",
    Partitions = 10,
    Replication = 3,
    Retention = new TopicConfigRetention { Ms = 2592000000, Bytes = -1 },
    Cleanup = new TopicConfigCleanup { Policy = "delete" }
};
```

## Configuration Options

### TopicConfig Properties

Configure Kafka topics with the following properties:

-  `Schema` (string, optional): Schema type name associated with the topic (default: null)
-  `Partitions` (int): Number of topic partitions (default: 1, max: number of cluster nodes)
-  `Replication` (short): Replication factor for topic partitions (default: 3)
-  `Retention.Ms` (long): Message retention time in milliseconds (default: 604800000 = 7 days)
-  `Retention.Bytes` (long): Maximum retention size in bytes (default: -1 = unlimited)
-  `Cleanup.Policy` (string): Cleanup policy for messages (default: "delete")

### Event Properties

Base properties for all events:

-  `CorrelationId` (Guid): Unique identifier for tracking related events
-  `Claims` (Dictionary): List of security and access claims on event
-  `ElevateToSystem` (bool): Flag indicating if event should be elevated to system action 
-  `RespondToGateway` (bool): Flag indicating if event should be sent back to a gateway service
-  `Payload` (T): Strongly-typed schema payload (for `Event<T>` only)

### Default Constants

**Topic Constants**:

-  `DEFAULT_REPLICATION`: 3
-  `DEFAULT_PARTITIONS`: 1
-  `DEFAULT_RETENTION_MS`: 604800000 (7 days)
-  `DEFAULT_RETENTION_BYTES`: -1 (unlimited)
-  `DEFAULT_CLEANUP_POLICY`: "delete"

**Event Constants & Statics**:

-  `NO_PAYLOAD_TYPE_JSON_KEY`: "__nopayload__"
-  `NoPayload`: typeof(void)

**Consumer Constants**:

-  `MAX_CONSUMER_FAILURES`: 5

**Serialization Statics**:

-  `JsonSerializerOptions`: camelCase naming policy

## Error Handling

The package uses standard .NET exceptions for error handling:

-  **Exception**: Thrown when topic registry or schema registry files are not properly structured
-  **FileNotFoundException**: Thrown when required configuration files are not found
-  **JsonException**: Thrown when JSON deserialization fails

Example error handling:

```csharp
try
{
    var registry = new TopicRegistry("topics.registry.json");
}
catch (FileNotFoundException) { /* Handle missing file */ }
catch (JsonException) { /* Handle malformed JSON */ }
catch (Exception) { /* Handle other errors */ }
```

## Advanced Features

### Event Correlation Tracking

```csharp
var initialEvent = Event.StartCorrelation(payload);
var followUpEvent = Event.ChainCorrelation(anotherPayload, initialEvent.CorrelationId);
```

### No-Payload Events

Create events without schemas for simple notifications:

```csharp
var notification = Event.StartCorrelation(respondToGateway: true);
```

## API Reference

### TopicRegistry Class

Loads and manages registered topics from JSON configuration files.

```csharp
public class TopicRegistry
{
    public TopicRegistry(
        string topicRegistryFile,
        string? topicTrashbinFile = null,
        ILogger<TopicRegistry>? logger = null);

    public Dictionary<string, TopicConfig> RegisteredTopics { get; }
    public Dictionary<string, TopicConfig>? TopicTrashbin { get; }
}
```

**Parameters**:

-  `topicRegistryFile`: Path to JSON file containing registered topics
-  `topicTrashbinFile`: Optional path to JSON file containing trashed/deprecated topics
-  `logger`: Optional logger for diagnostic output

**Properties**:

-  `RegisteredTopics`: Dictionary of active topic names and their configurations
-  `TopicTrashbin`: Dictionary of deprecated topic names and their configurations

### SchemaRegistry Class

Manages schema-to-topic mappings for consumers and producers.

```csharp
public class SchemaRegistry
{
   public SchemaRegistry(
      TopicRegistry topicRegistry
      string schemaRegistryFile,
      ILogger<SchemaRegistry>? logger = null);

   public Dictionary<Type, string[]> GetAppConsumers(string[] topics);
   public Type[] GetAppProducers(string[] topics);
}
```

**Methods**:
-  `GetAppConsumers(topics)`: Returns schema-to-topics mapping filtered by topic names for consumers
-  `GetAppProducers(topics)`: Returns array of schema types filtered by topic names for producers

### Event Class

Base class for all events with correlation support.

```csharp
public class Event
{
   public Guid CorrelationId { get; }
   public Dictionary<string, object> Claims { get; }
   public bool IsSystemElevated { get; }
   public bool RespondToGateway { get; }

   public static Event StartCorrelation(
      Dictionary<string, object>? claims = null, 
      bool isSystemElevated = false, 
      bool respondToGateway = false
   );

   public static Event ChainCorrelation(
      Guid correlationId,
      Dictionary<string, object>? claims = null, 
      bool isSystemElevated = false, 
      bool respondToGateway = false
   );
}
```

### Event&lt;T&gt; Class

Generic event class with strongly-typed schema payload.

```csharp
public class Event<T> : Event where T : Schema
{
   public T Payload { get; }

   public static Event<T> StartCorrelationn<T>(
      T payload,
      Dictionary<string, object>? claims = null, 
      bool isSystemElevated = false, 
      bool respondToGateway = false
   );

   public static Event<T> ChainCorrelationn<T>(
      Guid correlationId,
      T payload,
      Dictionary<string, object>? claims = null, 
      bool isSystemElevated = false, 
      bool respondToGateway = false
   );
}
```

### Schema Class

Abstract base class for all schema definitions.

```csharp
public abstract class Schema
{
    // Intentionally empty - derive to implement specific schemas
}
```

All custom schemas must inherit from this class.

### TopicConfig Class

Configuration for Kafka topic registration.

```csharp
public class TopicConfig
{
    public string? Schema { get; set; }
    public int Partitions { get; set; }
    public short Replication { get; set; }
    public TopicConfigRetention Retention { get; set; }
    public TopicConfigCleanup Cleanup { get; set; }
}

public class TopicConfigRetention
{
    public long Ms { get; set; }
    public long Bytes { get; set; }
}

public class TopicConfigCleanup
{
    public string Policy { get; set; }
}
```
