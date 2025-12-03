using Confluent.Kafka;
using Confluent.Kafka.SyncOverAsync;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using DealNexa.Sdk.Topic.Core;

namespace DealNexa.Sdk.Topic.Client
{
   internal sealed class ClientConsumer<T> : IDisposable where T : Event
   {
      private readonly string _groupId;
      private readonly CachedSchemaRegistryClient _schemaRegistryClient;
      private readonly IConsumer<string, T> _consumer;
      private readonly Dictionary<string, Action<ConsumeResult<string, T>>> _topicHandlers;

      internal ClientConsumer(string appKey, params string[] topics)
      {
         var schemaRegistryHost = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_HOST") ?? throw new Exception("SCHEMA_REGISTRY_HOST environment variable not found");
         var schemaRegistryPort = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_PORT") ?? throw new Exception("SCHEMA_REGISTRY_PORT environment variable not found");
         var kafkaNodesCount = Environment.GetEnvironmentVariable("KAFKA_NODES_COUNT") ?? throw new Exception("KAFKA_NODES_COUNT environment variable not found");
         var kafkaNodesName = Environment.GetEnvironmentVariable("KAFKA_NODES_NAME") ?? throw new Exception("KAFKA_NODES_NAME environment variable not found");
         var kafkaNodesListenerPort = Environment.GetEnvironmentVariable("KAFKA_NODES_LISTENER_PORT") ?? throw new Exception("KAFKA_NODES_LISTENER_PORT environment variable not found");
         var bootstrapServers = string.Join(",", Enumerable.Range(1, int.Parse(kafkaNodesCount)).Select(n => $"{kafkaNodesName}-{n}:{kafkaNodesListenerPort}"));

         Type? consumerPayloadType = null;
         var type = typeof(T);
         this._groupId = appKey;
         if (type.IsGenericType)
         {
            var eventType = typeof(Event<>).MakeGenericType(type);
            consumerPayloadType = eventType.GetGenericArguments()[0];
            this._groupId += $".{consumerPayloadType.Name}";
         }

         this._schemaRegistryClient = new CachedSchemaRegistryClient(new SchemaRegistryConfig
         {
            Url = $"http://{schemaRegistryHost}:{schemaRegistryPort}"
         });


         this._consumer = new ConsumerBuilder<string, T>(new ConsumerConfig
         {
            BootstrapServers = bootstrapServers,
            GroupId = this._groupId
         })
         .SetValueDeserializer(new AvroDeserializer<T>(this._schemaRegistryClient).AsSyncOverAsync())
         .Build();

         this._topicHandlers = new Dictionary<string, Action<ConsumeResult<string, T>>>();

         var registeredTopics = TopicRegistry.RegisteredTopics.Select(rt => rt.Key);
         var approvedTopics = registeredTopics.Intersect(topics);

         foreach (var topic in topics.Except(registeredTopics))
         {
            Console.WriteLine($"Topic '{topic}' is not registered. Ignoring attempt to subscribe to consumer.");
         }

         foreach (var topic in approvedTopics)
         {
            var payload = TopicRegistry.RegisteredTopics[topic].Payload;
            var payloadType = payload != null ? PayloadMapper.GetPayloadType(payload) : null;
            if (payloadType != consumerPayloadType)
            {
               throw new Exception($"Topic '{topic}' cannot be subscribed to consumer '{this._groupId}'. Expected topic to have payload configuration for '{consumerPayloadType?.Name}' but found '{payloadType?.Name}' ");
            }
         }

         this._consumer.Subscribe(approvedTopics);
      }

      internal void Consume(CancellationToken cancellationToken)
      { 
         var consumeResult = this._consumer.Consume(cancellationToken);
         if (!this._topicHandlers.TryGetValue(consumeResult.Topic, out Action<ConsumeResult<string, T>>? handler))
         {
            //Warning
            Console.WriteLine($"Consumer {this._groupId} received event for subscribed topic '{consumeResult.Topic}' but no handler was set for it. No action performed");
            return;
         }

         Console.WriteLine($"Consumer {this._groupId} received event for subscribed topic '{consumeResult.Topic}' with key {consumeResult.Message.Key}");
         handler(consumeResult);
      }

      internal void SetTopicHandler(string topic, Action<ConsumeResult<string, T>> handler)
      { 
         if(!this._consumer.Subscription.Contains(topic))
         { 
            throw new ArgumentException($"Consumer '{this._groupId}' does not have topic '{topic}' registered.");
         }

         this._topicHandlers[topic] = handler;
      }

      public void Dispose()
      {
         this._consumer.Close();
         this._consumer.Dispose();
         this._schemaRegistryClient.Dispose();
      }
   }
}
