using Confluent.Kafka;
using DealNexa.Sdk.Topic.Core;
using System.Collections.Concurrent;
using System.Reflection;

namespace DealNexa.Sdk.Topic.Client
{
    public sealed class TopicClientApp : IDisposable
    {
        private readonly string _name;
        private readonly ConcurrentDictionary<Type, IClientConsumer> _consumers;
        private readonly ConcurrentDictionary<Type, object> _producers;

        private CancellationToken _cancellationToken;

        //TODO: Add non static Logger interface or specific class as param and as readonly variable to replace all Console.Writeline in this file calls with it and to feed to producers and consumers.
        //TODO: Logger nullable gracefully degrades to simply using Console.Writeline? Or do you want to force the logger as an interface?
        private TopicClientApp(string app)
        {
            this._name = $"{app}-{Guid.NewGuid()}";
            this._consumers = new ConcurrentDictionary<Type, IClientConsumer>();
            this._producers = new ConcurrentDictionary<Type, object>();
        }

        public static TopicClientAppBuilder CreateBuilder()
        {
            return new TopicClientAppBuilder();
        }

        public static TopicClientApp Build(Dictionary<Type, string[]>? consumerSchemas = null, IEnumerable<Type>? producerSchemas = null)
        {
            var runningApp = Assembly.GetEntryAssembly()?.GetName().Name ?? throw new InvalidOperationException($"{nameof(TopicClientApp)} cannot be created outside an entry point project (Assembly.GetEntryAssembly() returned null).");
            var app = new TopicClientApp(runningApp);

            TopicClientConfig.PrintConfiguration();

            consumerSchemas ??= new Dictionary<Type, string[]>();
            producerSchemas ??= [];

            foreach (var schema in consumerSchemas)
            {
                var type = schema.Key;
                var topics = schema.Value;

                if (type != EventConstants.NoSchemaType)
                {
                    if (!typeof(Schema).IsAssignableFrom(type))
                    {
                        throw new ArgumentException($"Type {type.FullName} is invalid in concept. Type must inherit from {nameof(Schema)}");
                    }

                    var eventType = typeof(Event<>).MakeGenericType(type);
                    var consumerType = typeof(ClientConsumer<>).MakeGenericType(eventType);

                    var consumer = (IClientConsumer)(Activator.CreateInstance(
                        consumerType,
                        app._name,
                        topics
                    ) ?? throw new InvalidOperationException($"Failed to create consumer for {eventType.FullName}"));

                    app._consumers[type] = consumer;
                }
                else
                {
                    app._consumers[EventConstants.NoSchemaType] = new ClientConsumer<Event>(app._name, topics);
                }
            }

            foreach (var type in producerSchemas)
            {
                if (type != EventConstants.NoSchemaType)
                {
                    if (!typeof(Schema).IsAssignableFrom(type))
                    {
                        throw new ArgumentException($"Type {type.FullName} is invalid in concept. Type must inherit from {nameof(Schema)}");
                    }

                    var eventType = typeof(Event<>).MakeGenericType(type);
                    var producerType = typeof(ClientProducer<>).MakeGenericType(eventType);

                    var producer = Activator.CreateInstance(
                        type,
                        app._name
                    ) ?? throw new InvalidOperationException($"Failed to create consumer for {eventType.FullName}");

                    app._producers[type] = producer;
                }
                else
                {
                    app._producers[EventConstants.NoSchemaType] = new ClientProducer<Event>(app._name);
                }
            }

            return app;
        }

        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            this._cancellationToken = cancellationToken;

            try
            {
                var tasks = new List<Task>();

                foreach (var (_, consumer) in _consumers)
                {

                    Console.WriteLine($"Consumer {consumer.GroupId} listening...");
                    var task = Task.Run(async () =>
                    {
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
                                Console.WriteLine($"Error in consumer {consumer.GroupId}: {ex.Message}");
                                retries++;

                                if (retries > ConsumerConstants.MAX_CONSUMER_FAILURES)
                                {
                                    Console.WriteLine($"Consumer {consumer.GroupId} exceeded retry limit.");
                                    throw;
                                }

                                var resume = TimeSpan.FromSeconds(Math.Pow(2, retries));
                                Console.WriteLine($"Consumer {consumer.GroupId} resuming in {resume}s... (Retry {retries})");
                                await Task.Delay(resume, cancellationToken);
                            }
                        }
                    }, cancellationToken);

                    tasks.Add(task);
                }

                Console.WriteLine($"Client app '{this._name}' starting...");
                await Task.WhenAll(tasks);
                Console.WriteLine($"Client app '{this._name}' exitted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client app '{this._name}' {nameof(this.RunAsync)} unexpected error: {ex.Message} - Forcing shutdown...");
            }
        }

        public void SetTopicHandler<T>(string topic, Func<ConsumeResult<string, Event<T>>, CancellationToken, Task> handler) where T : Schema
        {
            var type = typeof(T);
            if (!this._consumers.TryGetValue(type, out var obj))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a consumer registered for schema type '{type.FullName}'");

            }

           ((ClientConsumer<Event<T>>)obj).SetTopicHandler(topic, handler);
        }

        public void SetTopicHandler(string topic, Func<ConsumeResult<string, Event>, CancellationToken, Task> handler)
        {
            if (!this._consumers.TryGetValue(EventConstants.NoSchemaType, out var consumer))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a consumer registered for schema type '{EventConstants.NoSchemaType.FullName}'");
            }

           ((ClientConsumer<Event>)consumer).SetTopicHandler(topic, handler);
        }

        public async Task PostEventAsync<T>(string topic, Event<T> e, string? partitionKey = null) where T : Schema
        {
            var type = typeof(T);
            if (!this._producers.TryGetValue(type, out var producer))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a producer registered for schema type '{EventConstants.NoSchemaType.FullName}'");
            }

            await ((ClientProducer<Event<T>>)producer).PostEventAsync(topic, e, partitionKey, this._cancellationToken);
        }

        public async Task PostEventAsync(string topic, Event e, string? partitionKey = null)
        {
            if (!this._producers.TryGetValue(EventConstants.NoSchemaType, out var producer))
            {
                throw new KeyNotFoundException($"Client app '{this._name}' doesn't have a producer registered for schema type '{EventConstants.NoSchemaType.FullName}'");
            }

            await ((ClientProducer<Event>)producer).PostEventAsync(topic, e, partitionKey, this._cancellationToken);
        }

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
        }
    }
}
