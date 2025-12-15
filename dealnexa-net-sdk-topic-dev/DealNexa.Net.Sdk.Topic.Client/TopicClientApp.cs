using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client.ClientConsumer;
using DealNexa.Net.Sdk.Topic.Client.ClientProducer;
using DealNexa.Net.Sdk.Topic.Client.DependencyInjection;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace DealNexa.Net.Sdk.Topic.Client
{
    /// <summary>
    /// Client application for managing topic consumers and producers.
    /// Provides lifecycle management, event posting, and handler registration.
    /// </summary>
    public sealed class TopicClientApp : ITopicClientApp, IDisposable
    {
        private readonly string _name;
        private readonly ConcurrentDictionary<Type, IClientConsumerRunner> _consumers;
        private readonly ConcurrentDictionary<Type, IClientProducer<Event>> _producers;

        private ILogger? _logger;
        private CancellationToken _cancellationToken;

        /// <param name="app"> Arbitrary value identifier used for logging and orchestration purposes.</param>
        public TopicClientApp(string app)
        {
            this._name = $"{app}-{Guid.NewGuid()}";
            this._consumers = new ConcurrentDictionary<Type, IClientConsumerRunner>();
            this._producers = new ConcurrentDictionary<Type, IClientProducer<Event>>();
        }

        /// <summary>
        /// Creates a new builder for configuring a TopicClientApp through .NET's Dependency Injection.
        /// </summary>
        public static TopicClientAppBuilder CreateBuilder()
        {
            return new TopicClientAppBuilder();
        }

        /// <summary>
        /// Builds the client app by registering consumers and producers for given schemas.
        /// </summary>
        /// <param name="consumerSchemas">Dictionary mapping schema types to topics for consumers. Default: empty.</param>
        /// <param name="producerSchemas">Enumerable of schema types for producers. Default: empty.</param>
        /// <param name="logger">Optional logger instance.</param>
        /// <exception cref="ArgumentException">Thrown if a provided Type does not inherit from <see cref="Schema"/>.</exception>
        /// <exception cref="InvalidOperationException">Thrown if a consumer or producer instance cannot be created.</exception>

        public void Build(Dictionary<Type, string[]>? consumerSchemas = null, IEnumerable<Type>? producerSchemas = null, ILogger? logger = null)
        {
            // Print global configuration settings ensures failure if required env variables are missing
            TopicClientConfig.PrintConfiguration();

            this._logger = logger;

            consumerSchemas ??= new Dictionary<Type, string[]>();
            producerSchemas ??= [];

            // Register consumers for each schema type
            foreach (var schema in consumerSchemas)
            {
                var type = schema.Key;
                var topics = schema.Value;

                // Validate if producer has payload through generics and build accordingly or a "no payload" handler
                if (type != EventConstants.NoPayload)
                {
                    // Only types inheriting from Schema can be used
                    if (!typeof(Schema).IsAssignableFrom(type))
                    {
                        throw new ArgumentException($"Type {type.FullName} is invalid in concept. Type must inherit from {nameof(Schema)}");
                    }

                    // Dynamically create consumer for the schema type
                    var eventType = typeof(Event<>).MakeGenericType(type);
                    var consumerType = typeof(ClientConsumer<>).MakeGenericType(eventType);

                    var consumer = (IClientConsumerRunner)(Activator.CreateInstance(
                        consumerType,
                        this._name,
                        true,
                        logger,
                        topics
                    ) ?? throw new InvalidOperationException($"Failed to create consumer for {eventType.FullName}"));

                    this._consumers[type] = consumer;
                }
                else
                {
                    // Create "no payload" consumer
                    this._consumers[EventConstants.NoPayload] = new ClientConsumer<Event>(this._name, true, logger, topics);
                }
            }

            // Register producers for each schema type
            foreach (var type in producerSchemas)
            {
                // Validate if producer has payload through generics and build accordingly or a "no payload" handler
                if (type != EventConstants.NoPayload)
                {
                    // Only types inheriting from Schema can be used
                    if (!typeof(Schema).IsAssignableFrom(type))
                    {
                        throw new ArgumentException($"Type {type.FullName} is invalid in concept. Type must inherit from {nameof(Schema)}");
                    }

                    // Dynamically create producer for the schema type
                    var eventType = typeof(Event<>).MakeGenericType(type);
                    var producerType = typeof(ClientProducer<>).MakeGenericType(eventType);

                    var producer = (IClientProducer<Event>)(Activator.CreateInstance(
                        type,
                        this._name,
                        this._logger
                    ) ?? throw new InvalidOperationException($"Failed to create consumer for {eventType.FullName}"));

                    this._producers[type] = producer;
                }
                else
                {
                    // Create "no payload" producer
                    this._producers[EventConstants.NoPayload] = new ClientProducer<Event>(this._name, logger);
                }
            }
        }

        /// <summary>
        /// Runs all registered consumers asynchronously with retry logic and cancellation support.
        /// </summary>
        /// <param name="cancellationToken">Token to stop consumers gracefully.</param>
        /// <exception cref="Exception">Thrown if a consumer exceeds retry limits on inner async task exceptions or an unexpected error occurs.</exception>
        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            this._cancellationToken = cancellationToken;

            try
            {
                var tasks = new List<Task>();

                // Start each consumer in its own task
                foreach (var (_, consumer) in this._consumers)
                {
                    TopicClientLogger.Log(
                        $"Consumer {consumer.GroupId} listening...",
                        this._logger,
                        LogLevel.Information
                    );
                    Console.WriteLine();

                    // Create asynchrounous task for one consumer
                    tasks.Add(Task.Run(async () =>
                    {
                        //Consumer loop with retry structure
                        var retries = 0;
                        while (!cancellationToken.IsCancellationRequested)
                        {
                            try
                            {
                                consumer.Consume(cancellationToken);
                                consumer.ThrowIfConsumeInnerTaskFailed();
                                retries = 0;
                            }
                            catch (Exception ex) when (ex is not OperationCanceledException)
                            {
                                TopicClientLogger.Log(
                                    $"Error in consumer {consumer.GroupId}: {ex.Message}",
                                    this._logger,
                                    LogLevel.Error
                                );
                                retries++;

                                if (retries > ConsumerConstants.MAX_CONSUMER_FAILURES)
                                {
                                    TopicClientLogger.Log(
                                        $"Consumer {consumer.GroupId} exceeded retry limit.",
                                        this._logger,
                                        LogLevel.Critical
                                    );
                                    throw;
                                }

                                // Exponential backoff before retry
                                var resume = TimeSpan.FromSeconds(Math.Pow(2, retries));
                                TopicClientLogger.Log(
                                    $"Consumer {consumer.GroupId} resuming in {resume}s... (Retry {retries})",
                                    this._logger,
                                    LogLevel.Warning
                                );
                                await Task.Delay(resume, cancellationToken);
                            }
                        }
                    }, cancellationToken));
                }

                TopicClientLogger.Log(
                    $"Client app '{this._name}' starting...",
                    this._logger,
                    LogLevel.Information
                );

                //App can finish when all consumers are stopped
                await Task.WhenAll(tasks);

                TopicClientLogger.Log(
                    $"Client app '{this._name}' stopping...",
                    this._logger,
                    LogLevel.Information
                );
            }
            catch (Exception ex)
            {
                TopicClientLogger.Log(
                    $"Client app '{this._name}' {nameof(this.RunAsync)} unexpected error: {ex.Message} - Forcing shutdown...",
                    this._logger,
                    LogLevel.Critical
                );
            }
        }

        /// <summary>
        /// Registers a handler for a specific topic with a typed schema consumer
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="topic">Topic to handle.</param>
        /// <param name="handler">Handler function to process consumed messages.</param>
        /// <exception cref="KeyNotFoundException">Thrown if no consumer is registered for the schema type.</exception>
        public void SetTopicHandler<T>(string topic, Func<ConsumeResult<string, Event<T>>, CancellationToken, Task> handler) where T : Schema
        {
            var type = typeof(T);
            if (!this._consumers.TryGetValue(type, out var consumer))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a consumer registered for schema type '{type.FullName}'");

            }

            ((IClientConsumer<Event<T>>)consumer).SetTopicHandler(topic, handler);
        }

        /// <summary>
        /// Registers a handler for a specific topic with to the "no payload" event consumer
        /// </summary>
        /// <param name="topic">Topic to handle.</param>
        /// <param name="handler">Handler function to process consumed messages.</param>
        /// <exception cref="KeyNotFoundException">Thrown if no consumer is registered for the "no payload" event.</exception>
        public void SetTopicHandler(string topic, Func<ConsumeResult<string, Event>, CancellationToken, Task> handler)
        {
            if (!this._consumers.TryGetValue(EventConstants.NoPayload, out var consumer))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a consumer registered for schema type '{EventConstants.NoPayload.FullName}'");
            }

            ((IClientConsumer<Event>)consumer).SetTopicHandler(topic, handler);
        }

        /// <summary>
        /// Posts a typed event to a topic using the appropriate producer.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="topic">Topic to which the event will be posted.</param>
        /// <param name="e">Event payload to post.</param>
        /// <param name="partitionKey">Optional partition key for message routing.</param>
        /// <exception cref="KeyNotFoundException">Thrown if no producer is registered for the schema type.</exception>
        public async Task PostEventAsync<T>(string topic, Event<T> e, string? partitionKey = null) where T : Schema
        {
            var type = typeof(T);
            if (!this._producers.TryGetValue(type, out var producer))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a producer registered for schema type '{EventConstants.NoPayload.FullName}'");
            }

            await producer.PostEventAsync(topic, e, partitionKey, this._cancellationToken);
        }

        /// <summary>
        /// Posts a "no payload" event to a topic using the appropriate producer.
        /// </summary>
        /// <param name="topic">Topic to which the event will be posted.</param>
        /// <param name="e">Event payload to post.</param>
        /// <param name="partitionKey">Optional partition key for message routing.</param>
        /// <exception cref="KeyNotFoundException">Thrown if no producer is registered for the "no payload" event.</exception>
        public async Task PostEventAsync(string topic, Event e, string? partitionKey = null)
        {
            if (!this._producers.TryGetValue(EventConstants.NoPayload, out var producer))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a producer registered for schema type '{EventConstants.NoPayload.FullName}'");
            }

            await producer.PostEventAsync(topic, e, partitionKey, this._cancellationToken);
        }

        /// <summary>
        /// Disposes registered consumers and producers, and clears the registries.
        /// </summary>
        public void Dispose()
        {
            foreach (var consumer in this._consumers.Values)
            {
                ((IDisposable)consumer)?.Dispose();
            }

            foreach (var producer in this._producers.Values)
            {
                ((IDisposable)producer)?.Dispose();
            }

            this._consumers.Clear();
            this._producers.Clear();
        }
    }
}