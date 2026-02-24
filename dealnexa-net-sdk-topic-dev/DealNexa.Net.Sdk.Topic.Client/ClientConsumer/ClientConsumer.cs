using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace DealNexa.Net.Sdk.Topic.Client.ClientConsumer
{
    /// <summary>
    /// Client consumer for processing events from topics.
    /// Manages topic subscriptions, event consumption, and handler execution.
    /// </summary>
    /// <typeparam name="T">Event type to be consumed (must inherit from <see cref="Event"/>).</typeparam>
    public sealed class ClientConsumer<T> : IClientConsumer<T> where T : Event
    {
        /// <summary>
        /// Group id used to group consumers for Kafka to distribute partitions to instances.
        /// </summary>
        public string GroupId { get; }

        /// <summary>
        /// Unique arbitraty identifier for the producer client intended for logging purposes.
        /// </summary>
        public string ClientId { get; }

        private readonly ILogger? _logger;
        private readonly IConsumer<string, T> _consumer;
        private readonly ConcurrentDictionary<Task, byte>? _concurrencyBag;
        private readonly Dictionary<string, Func<ConsumeResult<string, T>, CancellationToken, Task>> _topicHandlers;
        private KafkaException? _consumeException;
        private bool _consuming;

        /// <param name="appKey">Application key used to append to consumer group id.</param>
        /// <param name="appName">Application name used to append to consumer client id.</param>
        /// <param name="logger">Optional logger for diagnostic output.</param>
        /// <param name="useConcurrencyBag">Flag to activate concurrency bag for outside catching of async errors from consumer threads.</param>
        /// <param name="topics">Array of topics to subscribe to.</param>
        /// <exception cref="Exception">Thrown if a topic schema does not match the expected consumer schema type.</exception>
        public ClientConsumer(string appKey, string appName, bool useConcurrencyBag = true, ILogger? logger = null, params string[] topics)
        {
            // Consumer name is defined from the app key and the type of event
            Type consumerSchemaType = EventTypes.NoPayload;
            var type = typeof(T);
            this.GroupId = appKey;
            this.ClientId = appName;
            if (type.IsGenericType)
            {
                consumerSchemaType = type.GetGenericArguments()[0];
                this.GroupId += $".{consumerSchemaType.Name}";
                this.ClientId += $".{consumerSchemaType.Name}";
            }

            this._logger = logger;
            this._consumer = new ConsumerBuilder<string, T>(new ConsumerConfig
            {
                BootstrapServers = TopicClientConfig.BootstrapServers,
                GroupId = this.GroupId,
                ClientId = this.ClientId,
            })
            .SetValueDeserializer(new ClientConsumerDeserializer<T>(
                Serialization.JsonSerializerOptions,
                logger
            ))
            // Set logic for special cases in which consume exceptions need to be handled 
            // and thrown out into the retry structure of the app
            .SetErrorHandler((_, error) =>
            {
                // Set consume exception if operation cancelled is hit by the token timeout
                // due to brokers being down
                if (error.Code == ErrorCode.Local_AllBrokersDown)
                {
                    Interlocked.Exchange(ref this._consumeException, new KafkaException(error));
                }
            })
            .Build();

            if (useConcurrencyBag)
            {
                this._concurrencyBag = new ConcurrentDictionary<Task, byte>();
            }

            this._topicHandlers = new Dictionary<string, Func<ConsumeResult<string, T>, CancellationToken, Task>>();
            this._consumeException = null;

            // Check for unregistered topics to ignore and warns about them
            var registeredTopics = TopicClientConfig.TopicRegistry.RegisteredTopics.Select(rt => rt.Key);
            var approvedTopics = registeredTopics.Intersect(topics);

            foreach (var topic in topics.Except(registeredTopics))
            {
                this._logger?.LogWarning(
                    "Topic '{topic}' is not registered. Ignoring attempt to subscribe to consumer.",
                    topic
                );
            }

            // Validate the topic is of the same schema as the consumer
            foreach (var topic in approvedTopics)
            {
                var schema = TopicClientConfig.TopicRegistry.RegisteredTopics[topic].Schema;
                var schemaType = TopicClientConfig.SchemaRegistry.GetSchemaType(schema);
                if (schemaType != consumerSchemaType)
                {
                    throw new Exception($"Topic '{topic}' cannot be subscribed to consumer '{this.ClientId}'. Expected topic to have schema configuration for '{consumerSchemaType.FullName}' but found '{schemaType?.FullName ?? "[NO SCHEMA]"}'.");
                }
            }

            this._consumer.Subscribe(approvedTopics);

            this._logger?.LogInformation(
                "Consumer '{clientId}' registered topics: {topics}...",
                this.ClientId,
                string.Join(",", approvedTopics)
            );
            this._consuming = false;
        }

        /// <summary>
        /// Consumes a single event from subscribed topics and executes the corresponding handler.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <exception cref="ConsumeException">Thrown if all brokers are down during consumption.</exception>
        /// <exception cref="OperationCanceledException">Thrown if the operation is canceled.</exception>
        public void Consume(CancellationToken cancellationToken = default)
        {
            this._consumeException = null;
            ConsumeResult<string, T> consumeResult;

            try
            {
                consumeResult = this._consumer.Consume(cancellationToken);

                // If another type of action cancels the operation and it's related 
                // to the consumeException variable which is set by consumer inner issues
                // like brokers not being available to connect this needs to be sent upwards
                // to the retry structure
                var consumeException = Interlocked.Exchange(ref this._consumeException, null);
                if (consumeException != null)
                {
                    this._consuming = false;
                    throw consumeException;
                }

                if (!this._consuming)
                {
                    this._consuming = true;
                    this._logger?.LogInformation(
                        "Consumer '{clientId}' listening...",
                        this.ClientId
                    );
                }
            }
            catch (OperationCanceledException ocex) when (ocex.CancellationToken == cancellationToken)
            {
                // If the operation was cancelled due to the upper cancellation token being requested
                // this is expected behavior and not an error
                return;
            }

            if (!this._topicHandlers.TryGetValue(consumeResult.Topic, out var handler))
            {
                this._logger?.LogWarning(
                    "Consumer '{clientId}' received event for subscribed topic '{topic}' but no handler was set for it. No action performed",
                    this.ClientId,
                    consumeResult.Topic
                );
                return;
            }

            this._logger?.LogInformation(
                "Consumer '{clientId}' received event for subscribed topic '{topic}' with correlationId '{correlationId}'",
                this.ClientId,
                consumeResult.Topic,
                consumeResult.Message.Value.CorrelationId
            );

            // Because of exception handling this code can only be reached
            // if a consume operation actually brings back a message
            // The handler is called asynchronously so every operation can be managed
            // through a separated thread
            var task = Task.Run(async () =>
            {
                try
                {
                    await handler(consumeResult, cancellationToken);
                    this._logger?.LogInformation(
                        "Consumer '{clientId}' succesfully handled event for subscribed topic '{topic}' with correlationId '{correlationId}'",
                        this.ClientId,
                        consumeResult.Topic,
                        consumeResult.Message.Value.CorrelationId
                    );
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    // If the operation was cancelled due to the upper cancellation token being requested
                    // this is expected behavior and not an error
                    this._logger?.LogWarning(
                        "Consumer '{clientId}' cancellation requested on ongoing event for subscribed topic '{topic}' with correlationId '{correlationId}'.",
                        this.ClientId,
                        consumeResult.Topic,
                        consumeResult.Message.Value.CorrelationId
                    );
                    return;
                }
                catch (Exception ex)
                {
                    this._logger?.LogError(
                        "Consumer '{clientId}' handler for '{topic}' with correlationId '{correlationId}' failed: {message}",
                        this.ClientId,
                        consumeResult.Topic,
                        consumeResult.Message.Value.CorrelationId,
                        ex.Message
                    );
                    throw;
                }
            }, cancellationToken);

            // Having the handler in a separate thread means we can handle the exceptions inside
            // but these do not bubble up to the retry structure, therefore a concurrency bag
            // pattern here handles this connection.
            this._concurrencyBag?.TryAdd(task, 0);

            // If the task doesnt fail due to exceptions this removes
            // the task from the bag to make handling less expensive
            task.ContinueWith(t =>
            {
                this._concurrencyBag?.TryRemove(t, out _);
            }, TaskContinuationOptions.NotOnFaulted);
        }

        /// <summary>
        /// Concurrency bag support if you want your app get connected exceptions from asynchronous tasks
        /// Throws an exception if any inner consumer asynchronous tasks have failed.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown if one or more inner tasks are faulted.</exception>
        public void ThrowIfConsumeInnerTaskFailed()
        {
            var concurrencyBagHasFaultedTasks = false;

            if (this._concurrencyBag == null)
            {
                return;
            }

            // When called from outside (e.g.: the retry ecosystem in the app),
            // this function syncronously checks for failed tasks in the concurrency bag
            // and throws the stored exception outside of the thread.
            foreach (var item in this._concurrencyBag)
            {
                if (item.Key.IsFaulted)
                {
                    concurrencyBagHasFaultedTasks = true;
                    this._concurrencyBag.TryRemove(item);
                }
            }

            if (concurrencyBagHasFaultedTasks)
            {
                throw new InvalidOperationException($"Consumer '{this.ClientId}' has failed inner tasks on concurrency bag.");
            }
        }

        /// <summary>
        /// Registers a handler for a specific topic.
        /// </summary>
        /// <param name="topic">The topic name to handle.</param>
        /// <param name="handler">Handler function to process consumed messages.</param>
        /// <exception cref="ArgumentException">Thrown if the topic is not part of the consumer's subscription.</exception>
        public void SetTopicHandler(string topic, Func<ConsumeResult<string, T>, CancellationToken, Task> handler)
        {
            if (!this._consumer.Subscription.Contains(topic))
            {
                throw new ArgumentException($"Consumer '{this.ClientId}' does not have topic '{topic}' registered.");
            }

            this._topicHandlers[topic] = handler;
        }

        /// <summary>
        /// Clears the concurrencyBag and closes and disposes the consumer.
        /// </summary>
        public void Dispose()
        {
            this._concurrencyBag?.Clear();
            this._consumer.Close();
            this._consumer.Dispose();
        }
    }
}
