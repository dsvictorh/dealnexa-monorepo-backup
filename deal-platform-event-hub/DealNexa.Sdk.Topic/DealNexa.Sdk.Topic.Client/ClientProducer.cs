using Confluent.Kafka;
using DealNexa.Sdk.Topic.Core;

namespace DealNexa.Sdk.Topic.Client
{
    public sealed class ClientProducer<T> : IDisposable where T : Event
    {
        public string ClientId { get; }

        private readonly Type _schemaType;
        private readonly IProducer<string, T> _producer;

        //TODO: Add non static Logger interface or specific class as param and as readonly variable to replace all Console.Writeline in this file calls with it.
        //TODO: Logger nullable gracefully degrades to simply using Console.Writeline? Or do you want to force the logger as an interface?
        public ClientProducer(string appKey)
        {
            var type = typeof(T);
            this._schemaType = EventConstants.NoSchemaType;
            this.ClientId = appKey;
            if (type.IsGenericType)
            {
                this._schemaType = type.GetGenericArguments()[0];
                this.ClientId += $".{this._schemaType.Name}";
            }

            this._producer = new ProducerBuilder<string, T>(new ProducerConfig
            {
                BootstrapServers = TopicClientConfig.BootstrapServers,
                ClientId = this.ClientId
            })
            .SetValueSerializer(new ClientProducerSerializer<T>())
            .Build();
        }

        public async Task PostEventAsync(string topic, T e, string? partitionKey = null, CancellationToken cancellationToken = default)
        {
            var message = new Message<string, T>
            {
                Value = e
            };

            if (!string.IsNullOrWhiteSpace(partitionKey))
            {
                message.Key = partitionKey;
            }

            if (!TopicClientConfig.TopicRegistry.RegisteredTopics.TryGetValue(topic, out TopicConfig? topicConfig))
            {
                throw new ArgumentException($"Producer {this.ClientId} failed to post event to topic '{topic}'. Topic is not registered");
            }

            var schema = topicConfig.Schema;
            var schemaType = TopicClientConfig.SchemaRegistry.GetSchemaType(schema);
            if (schemaType != this._schemaType)
            {
                throw new Exception($"Topic '{topic}' cannot post to consumer '{this.ClientId}'. Expected topic to have schema configuration for '{this._schemaType.FullName}' but found '{schemaType?.FullName ?? "[NO SCHEMA]"}'.");
            }

            var timeoutCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCancellation.CancelAfter(TimeSpan.FromSeconds(25));

            Console.WriteLine($"Producer '{this.ClientId}' is posting a new event to topic '{topic}'");

            try
            {
                await this._producer.ProduceAsync(topic, message, timeoutCancellation.Token);
                Console.WriteLine($"Producer '{this.ClientId}' succesfully posted event to topic '{topic}'");
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine($"Producer '{this.ClientId}' timed out. Event failed to post.");
            }
        }

        public void Dispose()
        {
            try
            {
                Console.WriteLine($"Flushing producer '{this.ClientId}'");
                this._producer.Flush(TimeSpan.FromSeconds(10));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to flush producer '{this.ClientId}': {ex.Message}");
            }

            this._producer.Dispose();
        }
    }
}
