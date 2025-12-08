using Confluent.Kafka;
using DealNexa.Sdk.Topic.Core;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DealNexa.Sdk.Topic.Client
{
    public class TopicClientAppDependencyInjection
    {
        public IServiceCollection Services { get; }

        private readonly TopicClientApp _app;
        private readonly Type[] _schemaTypes;
        private readonly Dictionary<string, Type> _handlers;

        private ServiceProvider? _provider;

        //TODO: Add non static Logger interface or specific class as param and as readonly variable to change Connsole.Writeline in this file and to feed to TopicClientApp.
        //TODO: Logger nullable gracefully degrades to simply using Console.Writeline? Or do you want to force the logger as an interface?
        private TopicClientAppDependencyInjection(Dictionary<Type, string[]>? consumerSchemas, IEnumerable<Type>? producerSchemas, IServiceCollection services)
        {
            var app = TopicClientApp.Build(consumerSchemas, producerSchemas);

            this.Services = services;
            this.Services.AddSingleton(app);

            this._app = app;
            this._schemaTypes = consumerSchemas?.Select(cs => cs.Key).ToArray() ?? [];
            this._handlers = new Dictionary<string, Type>();
        }

        internal static TopicClientAppDependencyInjection Build(Dictionary<Type, string[]>? consumerSchemas, IEnumerable<Type>? producerSchemas, IServiceCollection services)
        {
            var app = new TopicClientAppDependencyInjection(consumerSchemas, producerSchemas, services);
            return app;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var app = this._app;
                using var provider = this.Services.BuildServiceProvider();
                this._provider = provider;

                await app.RunAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{nameof(TopicClientAppDependencyInjection)} runtime error: {ex.Message}");
            }
        }

        public async Task RunAsync()
        {
            using var cancellationTokenSource = new CancellationTokenSource();

            try
            {
                using var app = this._app;
                using var provider = this.Services.BuildServiceProvider();
                this._provider = provider;

                await app.RunAsync(cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{nameof(TopicClientAppDependencyInjection)} runtime error: {ex.Message}");
                cancellationTokenSource.Cancel();
            }
        }

        public void Run(CancellationToken cancellationToken)
        {
            this.RunAsync(cancellationToken).GetAwaiter().GetResult();
        }

        public void Run()
        {
            this.RunAsync().GetAwaiter().GetResult();
        }

        //TODO: Create Function to Add logger as a dependency of your choice (singleton or scoped, transient is not possible due to handlers being scoped)
        /*
        public TopicClientAppDependencyInjection UseLogger(whateverParams including logger object, or type (could required implementing the interface)) 
        {
            whatever logic
            this.Services.AddSingleton<Interface or Not, type>();
            or
            this.Services.AddSingleton<Interface>(object or type);
        } 
        */

        public TopicClientAppDependencyInjection MapTopicClientHandlers()
        {
            var handlerTypes = this.Services.GetTopicHandlerTypes();

            foreach (var handlerType in handlerTypes)
            {
                var topic = handlerType.GetCustomAttribute<TopicAttribute>()?.Topic ?? throw new Exception($"Topic handler {handlerType.Name} does not have {nameof(TopicAttribute)} attribute");
                if (this._handlers.TryGetValue(topic, out var registeredHandler))
                {
                    throw new Exception($"Topic handlers {handlerType.Name} and {registeredHandler.Name} have duplicate value on paramater {nameof(TopicAttribute.Topic)} for {nameof(TopicAttribute)} attribute");
                }

                var baseType = handlerType.BaseType!;
                if (baseType.IsGenericType)
                {
                    var schemaType = baseType.GetGenericArguments()[0];

                    var setTopicHandlerMethod = typeof(TopicClientApp)
                     .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                     .First(m => m.Name == nameof(TopicClientApp.SetTopicHandler) && m.IsGenericMethodDefinition)
                     .MakeGenericMethod(schemaType);

                    var getTopicHandlerMethod = typeof(TopicClientAppDependencyInjection)
                     .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
                     .First(m => m.Name == nameof(TopicClientAppDependencyInjection.GetTopicHandler) && m.IsGenericMethodDefinition)
                     .MakeGenericMethod(schemaType);

                    var topicHandlerDelegate = getTopicHandlerMethod.Invoke(this, []);
                    setTopicHandlerMethod.Invoke(this._app, [topic, topicHandlerDelegate]);
                }
                else
                {
                    this._app.SetTopicHandler(topic, this.GetTopicHandler());
                }

                this._handlers.Add(topic, handlerType);
            }

            return this;
        }

        private Func<ConsumeResult<string, Event<T>>, CancellationToken, Task> GetTopicHandler<T>() where T : Schema
        {
            return async (consumeResult, cancellationToken) =>
            {
                using var scope = this._provider!.CreateScope();
                var service = (TopicHandlerBase<T>)scope.ServiceProvider.GetRequiredService(this._handlers[consumeResult.Topic]);
                await service.Handle(consumeResult, cancellationToken);
            };
        }

        private Func<ConsumeResult<string, Event>, CancellationToken, Task> GetTopicHandler()
        {
            return async (consumeResult, cancellationToken) =>
            {
                using var scope = this._provider!.CreateScope();
                var service = (TopicHandlerBase)scope.ServiceProvider.GetRequiredService(this._handlers[consumeResult.Topic]);
                await service.Handle(consumeResult, cancellationToken);
            };
        }
    }
}
