using Confluent.Kafka;
using DealNexa.Sdk.Topic.Core;
using System.Collections.Concurrent;

namespace DealNexa.Sdk.Topic.Client
{
    public sealed class ClientConsumer<T> : IClientConsumer where T : Event
    {
        public string GroupId { get; }

        private readonly IConsumer<string, T> _consumer;
        private readonly ConcurrentDictionary<Task, byte> _concurrencyBag;
        private readonly Dictionary<string, Func<ConsumeResult<string, T>, CancellationToken, Task>> _topicHandlers;

        private KafkaException? _consumeException;

        //TODO: Add non static Logger interface or specific class as param and as readonly variable to replace all Console.Writeline in this file calls with it.
        //TODO: Logger nullable gracefully degrades to simply using Console.Writeline? Or do you want to force the logger as an interface?
        public ClientConsumer(string appKey, params string[] topics)
        {
            Type consumerSchemaType = EventConstants.NoSchemaType;
            var type = typeof(T);
            this.GroupId = appKey;
            if (type.IsGenericType)
            {
                consumerSchemaType = type.GetGenericArguments()[0];
                this.GroupId += $".{consumerSchemaType.Name}";
            }

            this._consumer = new ConsumerBuilder<string, T>(new ConsumerConfig
            {
                BootstrapServers = TopicClientConfig.BootstrapServers,
                GroupId = this.GroupId
            })
            .SetValueDeserializer(new ClientConsumerDeserializer<T>())
            .SetErrorHandler((_, error) => 
            { 
                if (error.Code == ErrorCode.Local_AllBrokersDown)
                { 
                    this._consumeException = new KafkaException(error);
                }
            })
            .Build();

            this._concurrencyBag = new ConcurrentDictionary<Task, byte>();
            this._topicHandlers = new Dictionary<string, Func<ConsumeResult<string, T>, CancellationToken, Task>>();
            this._consumeException = null;

            var registeredTopics = TopicClientConfig.TopicRegistry.RegisteredTopics.Select(rt => rt.Key);
            var approvedTopics = registeredTopics.Intersect(topics);

            foreach (var topic in topics.Except(registeredTopics))
            {
                Console.WriteLine($"Topic '{topic}' is not registered. Ignoring attempt to subscribe to consumer.");
            }

            foreach (var topic in approvedTopics)
            {
                var schema = TopicClientConfig.TopicRegistry.RegisteredTopics[topic].Schema;
                var schemaType = TopicClientConfig.SchemaRegistry.GetSchemaType(schema);
                if (schemaType != consumerSchemaType)
                {
                    throw new Exception($"Topic '{topic}' cannot be subscribed to consumer '{this.GroupId}'. Expected topic to have schema configuration for '{consumerSchemaType.FullName}' but found '{schemaType?.FullName ?? "[NO SCHEMA]"}' ");
                }
            }

            this._consumer.Subscribe(approvedTopics);
        }

        public void Consume(CancellationToken cancellationToken = default)
        {
            this._consumeException = null;

            ConsumeResult<string, T> consumeResult;
            var timeoutCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCancellation.CancelAfter(TimeSpan.FromSeconds(5));

            try
            { 
                consumeResult = this._consumer.Consume(timeoutCancellation.Token);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            { 
                return;
            }
            catch (OperationCanceledException)
            { 
                if (this._consumeException != null)
                { 
                    throw this._consumeException;
                }

                return;
            }

            if (!this._topicHandlers.TryGetValue(consumeResult.Topic, out var handler))
            {
                //Warning, doesnt failt the consumer.
                Console.WriteLine($"Consumer {this.GroupId} received event for subscribed topic '{consumeResult.Topic}' but no handler was set for it. No action performed");
                return;
            }

            Console.WriteLine($"Consumer {this.GroupId} received event for subscribed topic '{consumeResult.Topic}' with key {consumeResult.Message.Key}");
            var task = Task.Run(async () =>
            {
                try
                {
                    await handler(consumeResult, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    Console.WriteLine($"Consumer {this.GroupId} handler for '{consumeResult.Topic}' with key {consumeResult.Message.Key} failed: {ex.Message}");
                    throw;
                }
            }, cancellationToken);

            this._concurrencyBag.TryAdd(task, 0);

            task.ContinueWith(t =>
            {
                this._concurrencyBag.TryRemove(t, out _);
            }, TaskContinuationOptions.NotOnFaulted);
        }

        public void ThrowIfConsumeInnerTaskFailed()
        {
            foreach (var item in this._concurrencyBag)
            {
                if (item.Key.IsFaulted)
                {
                    this._concurrencyBag.TryRemove(item);
                    throw new InvalidOperationException($"Consumer '{this.GroupId}' has failed inner tasks.");
                }
            }
        }

        public void SetTopicHandler(string topic, Func<ConsumeResult<string, T>, CancellationToken, Task> handler)
        {
            if (!this._consumer.Subscription.Contains(topic))
            {
                throw new ArgumentException($"Consumer '{this.GroupId}' does not have topic '{topic}' registered.");
            }

            this._topicHandlers[topic] = handler;
        }

        public void Dispose()
        {
            this._consumer.Close();
            this._consumer.Dispose();
        }
    }
}
