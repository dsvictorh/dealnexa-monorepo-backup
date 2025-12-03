using Confluent.Kafka;
using DealNexa.Sdk.Topic.Core;
using System.Collections.Concurrent;
using System.Reflection;

namespace DealNexa.Sdk.Topic.Client
{
   public sealed class TopicClientApp : IDisposable
   {
      private readonly string _app;
      private readonly CancellationTokenSource _cancellationTokenSource;
      private readonly ConcurrentDictionary<Type, object> _consumers = new ConcurrentDictionary<Type, object>();
      private readonly ConcurrentDictionary<Type, object> _producers = new ConcurrentDictionary<Type, object>();

      private TopicClientApp(string app)
      {
         this._app = app;
         this._cancellationTokenSource = new CancellationTokenSource();
      }

      public static TopicClientApp Build(string serviceKey, Dictionary<Type, string[]>? consumerPayloads, IEnumerable<Type>? producerPayloads)
      {
         var runningApp = Assembly.GetEntryAssembly()?.GetName().Name ?? throw new InvalidOperationException("TopicClientApp cannot be withot an entry point project (Assembly.GetEntryAssembly() returned null).");
         var app = new TopicClientApp(runningApp);

         consumerPayloads ??= new Dictionary<Type, string[]>();
         producerPayloads ??= [];

         foreach (var payload in consumerPayloads)
         {
            var type = payload.Key;
            var topics = payload.Value;
            if (!typeof(Payload).IsAssignableFrom(type))
            {
               throw new ArgumentException($"Type {type.Name} is invalid in concept. Type myst inherit from {nameof(Payload)}");
            }

            var eventType = typeof(Event<>).MakeGenericType(type);
            var consumerType = typeof(ClientConsumer<>).MakeGenericType(eventType);

            var consumer = Activator.CreateInstance(
                type,
                serviceKey,
                topics
            ) ?? throw new InvalidOperationException($"Failed to create consumer for {eventType.Name}");

            app._consumers[eventType] = consumer;
         }

         foreach (var type in producerPayloads)
         {
            if (!typeof(Payload).IsAssignableFrom(type))
            {
               throw new ArgumentException($"Type {type.Name} is invalid in concept. Type myst inherit from {nameof(Payload)}");
            }

            var eventType = typeof(Event<>).MakeGenericType(type);
            var producerType = typeof(ClientProducer<>).MakeGenericType(eventType);

            var producer = Activator.CreateInstance(
                type,
                serviceKey
            ) ?? throw new InvalidOperationException($"Failed to create consumer for {eventType.Name}");

            app._producers[eventType] = producer;
         }

         return app;
      }

      public async Task RunAsync()
      {
         Console.CancelKeyPress += (s, e) =>
         {
            e.Cancel = true;
            if (!this._cancellationTokenSource.IsCancellationRequested)
            {
               Console.WriteLine($"Client app '{this._app}' terminating...");
               this._cancellationTokenSource.Cancel();
            }
         };

         AppDomain.CurrentDomain.ProcessExit += (s, e) =>
         {
            if (!this._cancellationTokenSource.IsCancellationRequested)
            {
               Console.WriteLine($"Client app '{this._app}' terminating...");
               this._cancellationTokenSource.Cancel();
            }
         };

         while (!this._cancellationTokenSource.Token.IsCancellationRequested)
         {
            try
            {
               var tasks = new List<Task>();

               foreach (var consumer in _consumers)
               {
                  var task = Task.Run(() =>
                  {
                     while (!this._cancellationTokenSource.IsCancellationRequested)
                     {
                        try
                        {
                           ((ClientConsumer<Event>)consumer.Value).Consume(this._cancellationTokenSource.Token);
                        }
                        catch (OperationCanceledException)
                        {
                           break;
                        }
                        catch (Exception ex)
                        {
                           Console.WriteLine($"Error in consumer {consumer.Key.Name}: {ex.Message}");
                        }
                     }
                  }, this._cancellationTokenSource.Token);

                  tasks.Add(task);
               }

               await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException)
            {
               break;
            }
            catch (Exception ex)
            {
               Console.WriteLine($"Client app '{this._app}' {nameof(this.RunAsync)} error: {ex.Message}");
               if (!this._cancellationTokenSource.IsCancellationRequested)
               {
                  Console.WriteLine($"Client app '{this._app}' terminating...");
                  this._cancellationTokenSource.Cancel();
               }
            }
         }
      }

      public void SetTopicHandler<T>(string topic, Action<ConsumeResult<string, Event<T>>> handler) where T : Payload
      {
         var type = typeof(T);
         if (!this._consumers.TryGetValue(type, out var consumer))
         {
            throw new KeyNotFoundException($"Client app '{this._app}' doesn't have a consumer registered for payload type '{type.Name}'");

         }

         ((ClientConsumer<Event<T>>)consumer).SetTopicHandler(topic, handler);
      }

      public void SetTopicHandler(string topic, Action<ConsumeResult<string, Event>> handler)
      {
         if (!this._consumers.TryGetValue(EventTypes.NoPayloadEventKey, out var consumer))
         {
            throw new KeyNotFoundException($"Client app '{this._app}' doesn't have a consumer registered for payload type '[NoPayload]'");
         }

         ((ClientConsumer<Event>)consumer).SetTopicHandler(topic, handler);
      }

      public async Task PostEventAsync<T>(string topic, Event<T> e, string? partitionKey) where T : Payload
      {
         var type = typeof(T);
         if (!this._producers.TryGetValue(type, out var producer))
         {
            throw new KeyNotFoundException($"Client app '{this._app}' doesn't have a producer registered for payload type '{type.Name}'");
         }

         await ((ClientProducer<Event<T>>)producer).PostEventAsync(topic, e, partitionKey, this._cancellationTokenSource.Token);
      }

      public async Task PostEventAsync(string topic, Event e, string? partitionKey)
      {
         if (!this._producers.TryGetValue(EventTypes.NoPayloadEventKey, out var producer))
         {
            throw new KeyNotFoundException($"Client app '{this._app}' doesn't have a producer registered for payload type '[NoPayload]'");
         }

         await ((ClientProducer<Event>)producer).PostEventAsync(topic, e, partitionKey, this._cancellationTokenSource.Token);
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
