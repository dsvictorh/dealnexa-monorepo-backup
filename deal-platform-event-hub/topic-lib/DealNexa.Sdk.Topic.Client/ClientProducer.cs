using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using DealNexa.Sdk.Topic.Core;

namespace DealNexa.Sdk.Topic.Client
{
   internal sealed class ClientProducer<T>: IDisposable where T : Event
   {
      private readonly string _clientId;
      private readonly Type? _payloadType;
      private readonly CachedSchemaRegistryClient _schemaRegistryClient;
      private readonly IProducer<string, T> _producer;

      internal ClientProducer(string appKey)
      {
         var schemaRegistryHost = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_HOST") ?? throw new Exception("SCHEMA_REGISTRY_HOST environment variable not found");
         var schemaRegistryPort = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_PORT") ?? throw new Exception("SCHEMA_REGISTRY_PORT environment variable not found");
         var kafkaNodesCount = Environment.GetEnvironmentVariable("KAFKA_NODES_COUNT") ?? throw new Exception("KAFKA_NODES_COUNT environment variable not found");
         var kafkaNodesName = Environment.GetEnvironmentVariable("KAFKA_NODES_NAME") ?? throw new Exception("KAFKA_NODES_NAME environment variable not found");
         var kafkaNodesListenerPort = Environment.GetEnvironmentVariable("KAFKA_NODES_LISTENER_PORT") ?? throw new Exception("KAFKA_NODES_LISTENER_PORT environment variable not found");
         var bootstrapServers = string.Join(",", Enumerable.Range(1, int.Parse(kafkaNodesCount)).Select(n => $"{kafkaNodesName}-{n}:{kafkaNodesListenerPort}")); 

         var type = typeof(T);
         this._clientId = appKey;
         if (type.IsGenericType)
         {
            var eventType = typeof(Event<>).MakeGenericType(type);
            this._payloadType = eventType.GetGenericArguments()[0];
            this._clientId += $".{this._payloadType.Name}";
         }

         this._schemaRegistryClient = new CachedSchemaRegistryClient(new SchemaRegistryConfig
         {
            Url = $"http://{schemaRegistryHost}:{schemaRegistryPort}",
         });

         this._producer = new ProducerBuilder<string, T>(new ProducerConfig 
         { 
            BootstrapServers = bootstrapServers,
            ClientId = this._clientId
         })
         .SetValueSerializer(new AvroSerializer<T>(this._schemaRegistryClient))
         .Build();
      }

      internal async Task PostEventAsync(string topic, T e, string? partitionKey, CancellationToken cancellationToken)
      {
         var message = new Message<string, T>
         {
            Value = e
         };

         if (!string.IsNullOrWhiteSpace(partitionKey))
         { 
            message.Key = partitionKey;
         }

         if (!TopicRegistry.RegisteredTopics.TryGetValue(topic, out TopicConfig? topicConfig))
         { 
            throw new ArgumentException($"Producer {this._clientId} failed to post event to topic '{topic}'. Topic is not registered");
         }

         var payload = topicConfig.Payload;
         var payloadType = payload != null ? PayloadMapper.GetPayloadType(payload) : null;
         if (payloadType != this._payloadType)
         {
            throw new Exception($"Topic '{topic}' cannot post to consumer '{this._clientId}'. Expected topic to have payload configuration for '{this._payloadType?.Name}' but found '{payloadType?.Name}' ");
         }

         Console.WriteLine($"Producer '{this._clientId}' is posting a new event to topic '{topic}'");
         await this._producer.ProduceAsync(topic, message, cancellationToken);
      }

      public void Dispose()
      {
         try
         {
            Console.WriteLine($"Flushing producer '{this._clientId}'");
            this._producer.Flush(TimeSpan.FromSeconds(10));
         }
         catch(Exception ex)
         { 
            Console.WriteLine($"Failed to flush producer '{this._clientId}': {ex.Message}");
         }

         this._producer.Dispose();
         this._schemaRegistryClient.Dispose();
      }
   }
}
