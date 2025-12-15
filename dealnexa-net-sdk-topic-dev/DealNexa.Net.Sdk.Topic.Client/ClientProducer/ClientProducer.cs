using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Client.ClientProducer
{
    /// <summary>
    /// Client producer for posting events to topics.
    /// Handles schema validation, serialization, and logging.
    /// </summary>
    /// <typeparam name="T">Event type to be produced (must inherit from <see cref="Event"/>).</typeparam>
    public sealed class ClientProducer<T> : IClientProducer<T> where T : Event
    {
        /// <summary>
        /// Unique arbitraty identifier for the producer client intended for logging purposes.
        /// </summary>
        public string ClientId { get; }

        private readonly Type _schemaType;
        private readonly ILogger? _logger;
        private readonly IProducer<string, T> _producer;

        /// <param name="appKey">Application key used to append to producer client id.</param>
        /// <param name="logger">Optional logger for diagnostic output.</param>
        /// <exception cref="ArgumentException">Thrown if schema type resolution fails.</exception>
        /// <exception cref="KafkaException">Thrown if the producer cannot be built.</exception>
        public ClientProducer(string appKey, ILogger? logger = null)
        {
            // Producer name is defined from the app key and the type of event
            var type = typeof(T);
            this._schemaType = EventConstants.NoPayload;
            this.ClientId = appKey;
            if (type.IsGenericType)
            {
                this._schemaType = type.GetGenericArguments()[0];
                this.ClientId += $".{this._schemaType.Name}";
            }

            this._logger = logger;
            this._producer = new ProducerBuilder<string, T>(new ProducerConfig
            {
                BootstrapServers = TopicClientConfig.BootstrapServers,
                ClientId = this.ClientId
            })
            .SetValueSerializer(new ClientProducerSerializer<T>(
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase },
                logger
            ))
            .Build();
        }

        /// <summary>
        /// Posts an event to the specified topic asynchronously.
        /// Validates schema compatibility before producing.
        /// </summary>
        /// <param name="topic">The topic to which the event will be posted.</param>
        /// <param name="e">The event to post.</param>
        /// <param name="partitionKey">Optional partition key for message routing.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous produce operation.</returns>
        /// <exception cref="ArgumentException">Thrown if the topic is not registered in the <see cref="TopicClientConfig.TopicRegistry"/>.</exception>
        /// <exception cref="Exception">Thrown if the topic schema does not match the producer schema type.</exception>
        /// <exception cref="TaskCanceledException">Thrown if the operation times out before completion.</exception>
        /// <exception cref="ProduceException{TKey,TValue}">Thrown if Kafka fails to deliver the message.</exception>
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

            TopicClientLogger.Log(
                $"Producer '{this.ClientId}' is posting a new event to topic '{topic}'",
                this._logger,
                LogLevel.Information
            );

            try
            {
                await this._producer.ProduceAsync(topic, message, timeoutCancellation.Token);
                TopicClientLogger.Log(
                    $"Producer '{this.ClientId}' succesfully posted event to topic '{topic}'",
                    this._logger,
                    LogLevel.Information
                );
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                TopicClientLogger.Log(
                    $"Producer '{this.ClientId}' timed out. Event failed to post.",
                    this._logger,
                    LogLevel.Error
                );
            }
        }

        /// <summary>
        /// Flushes and disposes the producer.
        /// Ensures all pending messages are delivered before disposal.
        /// </summary>
        /// <exception cref="Exception">Thrown if flushing the producer fails.</exception>
        public void Dispose()
        {
            try
            {
                TopicClientLogger.Log(
                    $"Flushing producer '{this.ClientId}'",
                    this._logger
                );
                this._producer.Flush(TimeSpan.FromSeconds(10));
            }
            catch (Exception ex)
            {
                TopicClientLogger.Log(
                    $"Failed to flush producer '{this.ClientId}': {ex.Message}",
                    this._logger,
                    LogLevel.Error
                );
            }

            this._producer.Dispose();
        }
    }
}