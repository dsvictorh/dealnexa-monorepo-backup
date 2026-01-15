# DealNexa.Net.Sdk.Topic.Client

Kafka client implementation for building event-driven .NET applications with producer and consumer functionality, schema support, and dependency injection integration.

## Overview

`DealNexa.Net.Sdk.Topic.Client` provides a high-level Kafka client abstraction for .NET applications. This package includes consumer and producer implementations with schema validation, topic handler base classes for processing events, dependency injection support via `TopicClientApp`, configuration management with environment variables, attribute-based topic routing, and built-in logging and error handling. It builds on top of `DealNexa.Net.Sdk.Topic.Core` and uses Confluent.Kafka for underlying Kafka operations.

## Features

- **TopicClientApp**: Application container for managing consumers and producers
- **Consumer Support**: Strongly-typed event consumers with schema validation and handler registration
- **Producer Support**: Type-safe event producers with partition key support
- **Topic Handlers**: Abstract base classes for implementing event processing logic
- **Dependency Injection**: Builder pattern with Microsoft.Extensions.DependencyInjection integration
- **Topic Attribute**: Declarative topic routing via attributes
- **Environment Configuration**: Centralized configuration via environment variables
- **Correlation Tracking**: Built-in support for event correlation across services
- **Concurrency Management**: Concurrent event processing with error tracking
- **Logging Integration**: Microsoft.Extensions.Logging and Serilog support

## Installation

```bash
dotnet add package DealNexa.Net.Sdk.Topic.Client
```

## Dependencies

- **Confluent.Kafka**: Kafka client library for .NET
- **DealNexa.Net.Sdk.Topic.Core**: Core topic components (schemas, events, registries)
- **DealNexa.Net.Sdk.Logging.Serilog**: Serilog logging implementation
- **Microsoft.Extensions.DependencyInjection**: Dependency injection container
- **Microsoft.Extensions.Logging.Abstractions**: Logging abstraction layer

## Configuration

### Environment Variables

Configure Kafka connection and registry files:

```bash
GLOBAL_SCHEMA_REGISTRY_FILE=schema.registry.json
GLOBAL_TOPIC_REGISTRY_FILE=topics.registry.json
GLOBAL_KAFKA_NODES_NAME=kafka-node
GLOBAL_KAFKA_NODES_COUNT=3
GLOBAL_KAFKA_NODES_LISTENER_PORT=9092

KAFKA_NODES_VOTER_PORT=9093
KAFKA_CLUSTER_ID=cluster-id
KAFKA_AUTO_CREATE_TOPICS_ENABLE=false
```

### Configuration Files

See [DealNexa.Net.Sdk.Topic.Core](../DealNexa.Net.Sdk.Topic.Core/README.md) for details on `schema.registry.json` and `topics.registry.json` file formats.

## Usage

### Standalone TopicClientApp

```csharp
var app = new TopicClientApp("my-service");

app.Build(
   [ "user.login", "nopayload.consume-topic" ],
   [ "gateway.respond" ],
   logger
);

// Register handlers
app.SetTopicHandler<UserCredentials>("user.login", async (result, cancellationToken) => 
{ 
   var correlationId = result.Message.Value.CorrelationId;
   var data = result.Message.Value.Payload;

   /* DO SOMETHING*/

   var e = Event.ChainCorrelation(correlationId, newPayload);
   await app.PostEventAsync<GatewayResponse>("gateway.respond", e); 
});
app.SetTopicHandler("nopayload.consume-topic", async (result, cancellationToken) => 
{ 
   var correlationId = result.Message.Value.CorrelationId;

   /* DO SOMETHING*/
   
   var e = Event.ChainCorrelation(correlationId, newPayload);
   await app.PostEventAsync<GatewayResponse>("gateway.respond", e);
});

// Start consuming
await app.RunAsync(cancellationToken);
```

### Using Dependency Injection

```csharp
var builder = TopicClientApp.CreateBuilder();

builder.Services.AddTopicClientHandlers();

// Build the app
var app = builder.Build(
   [ "user.login", "nopayload.consume-topic" ],
   [ "gateway.respond", "do.something" ]
);

app.MapTopicClientHandlers();

app.Run();
```

### Creating Topic Handlers

```csharp
[Topic("user.login")]
public class UserLoginHandler : TopicHandlerBase<UserCredentials>
{
   private readonly ITopicClientApp _topicClientApp;
   private readonly ILogger<UserLoginHandler> _logger;

   public UserLoginHandler(ITopicClientApp topicClientApp, ILogger<UserLoginHandler> logger)
   {
      this._topicClientApp = topicClientApp;
      this._logger = logger;
   }

   public override async Task Handle(
      ConsumeResult<string, Event<UserCredentials>> result,
      CancellationToken cancellationToken)
   {
      var correlationId = result.Message.Value.CorrelationId;
      var data = result.Message.Value.Payload;

      /* DO SOMETHING */

      var e = Event.ChainCorrelation(correlationId, newPayload);
      await this._topicClientApp.PostEventAsync("gateway.respond", e);
   }
}

// Handler without payload
[Topic("nopayload.consume-topic")]
public class NotificationHandler : TopicHandlerBase
{
   private readonly ITopicClientApp _topicClientApp;
   private readonly ILogger<NotificationHandler> _logger;

   public NotificationHandler(ITopicClientApp topicClientApp, ILogger<NotificationHandler> logger)
   {
      this._topicClientApp = topicClientApp;
      this._logger = logger;
   }

   public override async Task Handle(
      ConsumeResult<string, Event> result,
      CancellationToken cancellationToken)
   {
      var correlationId = result.Message.Value.CorrelationId;

      /* DO SOMETHING */

      var e = Event.ChainCorrelation(correlationId, newPayload);
      await this._topicClientApp.PostEventAsync("gateway.respond", e);
   }
}
```

### Posting Events

```csharp
public class SomeService
{
    private readonly ITopicClientApp _topicApp;

    public SomeService(ITopicClientApp topicApp)
    {
        _topicApp = topicApp;
    }

    public async Task DoSomething(SomeData data)
    {
        var e = Event.StartCorrelation(data);
        await _topicApp.PostEventAsync("do.something", e);
    }
}
```

### Integration with ASP.NET Core

```csharp
var builder = WebApplication.CreateBuilder(args);

// SERVICES
builder.Services.AddControllers();
builder.Services.AddScoped<ISomeClass, SomeClass>();

//PRODUCERS
builder.Services.AddTopicClientProducer<UserCredentials>("my-asp-app");

//CONSUMERS
builder.Services.AddTopicClientConsumer<GatewayResponse>("my-asp-app", false, "gateway.respond");

//WORKERS
builder.Services.AddHostedService<SomeWorkerClass>();

var app = builder.Build();

app.Run();
```

## Inject Producers
```csharp 
public class SomeClass : ISomeClass
 {
   private readonly IClientProducer<Event<UserCredentials>> _clientProducer;

   public SomeClass(
      IClientProducer<Event<UserCredentials>> clientProducer
   )
   {
      this._clientProducer = clientProducer;
   }

   public void DoSomething()
   {
      var e = Event.StartCorrelation(payload);
      await this._clientProducer.PostEventAsync("user.login", e, cancellationToken: cancellationToken);      
   }
}
```

## Inject Consumers
```csharp 
public class SomeWorkerClass
{
   private readonly IClientConsumer<Event<GatewayResponse>> _clientConsumer;

   public SomeWorkerClass(
      IClientConsumer<Event<GatewayResponse>> clientConsumer
   )
   {
      this._clientConsumer = clientConsumer;
   }

   protected override async Task ExecuteAsync(CancellationToken cancellationToken)
   {
      this._clientConsumer.SetTopicHandler("gateway.respond", async (consumerResult, cancellationToken) =>
      {
         //DO SOMETHING
      });

      while (!cancellationToken.IsCancellationRequested)
      {
            try
            {
               this._clientConsumer.Consume(cancellationToken);
            }
            catch (KafkaException kex)
            {
               this._logger.LogError(
                  kex, 
                  "Consumer '{groupdId}' failed.",
                  this._clientConsumer.GroupId
               );
            }
      }
   }
}
```

## Configuration Options

### TopicClientApp Constructor

```csharp
public TopicClientApp(string app)
```

- `app`: Application identifier used for consumer group ID and logging

### Build Method

```csharp
public void Build(
    string[]? consumerTopics = null,
    string[]? producerTopics = null,
    ILogger? logger = null)
```

- `consumerTopics`: Array of topic names for consumer registration
- `producerTopics`: Array of topic names for producer registration
- `logger`: Optional logger instance for diagnostics

### Environment Constants

- `GLOBAL_SCHEMA_REGISTRY_FILE`: Path to schema registry JSON file
- `GLOBAL_TOPIC_REGISTRY_FILE`: Path to topic registry JSON file
- `GLOBAL_KAFKA_NODES_NAME`: Kafka node hostname prefix
- `GLOBAL_KAFKA_NODES_COUNT`: Number of Kafka brokers in cluster
- `GLOBAL_KAFKA_NODES_LISTENER_PORT`: Kafka listener port
- `KAFKA_NODES_VOTER_PORT`: Kafka voter port
- `KAFKA_CLUSTER_ID`: Kafka cluster id
- `KAFKA_AUTO_CREATE_TOPICS_ENABLE`: Kafka auto create topics enable

## Advanced Features

### Partition Key Routing

```csharp
// Events with same partition key go to same partition
await topicApp.PostEventAsync(
    "user.events",
    userEvent,
    partitionKey: userId.ToString()
);
```

### Event Correlation

```csharp
// Start correlation in one service
var initialEvent = Event.StartCorrelation(userSchema, respondToGateway: false);
await topicApp.PostEventAsync("user.created", initialEvent);

// Continue correlation in another service
public override async Task Handle(ConsumeResult<string, Event<UserCreatedSchema>> result, CancellationToken ct)
{
    var correlationId = result.Message.Value.CorrelationId;
    var followUpEvent = Event.ContinueCorrelation(correlationId, orderSchema);
    await _topicApp.PostEventAsync("order.created", followUpEvent);
}
```

### Lifecycle Management

```csharp
var cts = new CancellationTokenSource();

// Start consuming in background
var consumeTask = topicApp.RunAsync(cts.Token);

// Graceful shutdown
cts.Cancel();
await consumeTask;

// Dispose resources
topicApp.Dispose();
```

## API Reference

### TopicClientApp Class

Main application class for managing Kafka producers and consumers.

```csharp
public sealed class TopicClientApp : ITopicClientApp, IDisposable
{
    public TopicClientApp(string app);
    public static TopicClientAppBuilder CreateBuilder();
    public void Build(string[]? consumerTopics = null, string[]? producerTopics = null, ILogger? logger = null);
    public void RegisterHandler<T>(TopicHandlerBase<T> handler) where T : Schema;
    public void RegisterHandler(TopicHandlerBase handler);
    public void RegisterHandlerFromDI<T, THandler>() where T : Schema where THandler : TopicHandlerBase<T>;
    public Task RunAsync(CancellationToken cancellationToken);
    public Task PostEventAsync<T>(string topic, Event<T> e, string? partitionKey = null) where T : Schema;
    public Task PostEventAsync(string topic, Event e, string? partitionKey = null);
    public void Dispose();
}
```

### ITopicClientApp Interface

```csharp
public interface ITopicClientApp
{
    Task PostEventAsync<T>(string topic, Event<T> e, string? partitionKey = null) where T : Schema;
    Task PostEventAsync(string topic, Event e, string? partitionKey = null);
}
```

### TopicHandlerBase&lt;T&gt; Class

```csharp
public abstract class TopicHandlerBase<T> where T : Schema
{
    public abstract Task Handle(ConsumeResult<string, Event<T>> result, CancellationToken cancellationToken);
}
```

### TopicHandlerBase Class

```csharp
public abstract class TopicHandlerBase
{
    public abstract Task Handle(ConsumeResult<string, Event> result, CancellationToken cancellationToken);
}
```

### TopicAttribute

```csharp
[AttributeUsage(AttributeTargets.Class)]
public sealed class TopicAttribute : Attribute
{
    public TopicAttribute(string topic);
    public string Topic { get; }
}
```

### TopicClientConfig Class

```csharp
public static class TopicClientConfig
{
    public static TopicRegistry TopicRegistry { get; }
    public static SchemaRegistry SchemaRegistry { get; }
    public static string BootstrapServers { get; }
    public static void PrintConfiguration();
}
```
