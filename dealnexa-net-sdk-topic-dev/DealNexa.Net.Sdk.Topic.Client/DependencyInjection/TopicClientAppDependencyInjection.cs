using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Client.Extensions;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DealNexa.Net.Sdk.Topic.Client.DependencyInjection
{
    /// <summary>
    /// Provides dependency injection support for <see cref="TopicClientApp"/>.
    /// Manages service registration, handler mapping, and application lifecycle.
    /// </summary>
    public class TopicClientAppDependencyInjection
    {
        /// <summary>
        /// The service provider used to register dependencies for the topic client app.
        /// </summary>
        public IServiceProvider Services { get; }

        private readonly TopicClientApp _app;
        private readonly Dictionary<string, Type> _handlers;
        private readonly IServiceCollection _services;

        /// <param name="services">The service collection to use for dependency injection.</param>
        /// <exception cref="InvalidOperationException">Thrown if called outside an entry point project (no entry assembly).</exception>
        private TopicClientAppDependencyInjection(IServiceCollection services)
        {
            var runningApp = Assembly
                                .GetEntryAssembly()?
                                .GetName().Name ??
                                    throw new InvalidOperationException($"{nameof(TopicClientApp)} cannot be created outside an entry point project (Assembly.GetEntryAssembly() returned null).");

            this._app = new TopicClientApp(runningApp);
            this._handlers = new Dictionary<string, Type>();
            this._services = services;

            services.AddSingleton<ITopicClientApp>(_app);

            this.Services = services.BuildServiceProvider();
        }

        /// <summary>
        /// Builds a <see cref="TopicClientAppDependencyInjection"/> instance using the provided schema configurations.
        /// </summary>
        /// <param name="consumerTopics">Array of topics to be used by consumers.</param>
        /// <param name="producerTopics">Array of topics to be used by producers.</param>
        /// <param name="services">The service collection to use for dependency injection.</param>
        /// <returns>A configured <see cref="TopicClientAppDependencyInjection"/> instance.</returns>
        internal static TopicClientAppDependencyInjection Build(string[]? consumerTopics, string[]? producerTopics, IServiceCollection services)
        {
            var dependencyInjectionApp = new TopicClientAppDependencyInjection(services);

            dependencyInjectionApp._app.Build(consumerTopics, producerTopics, dependencyInjectionApp.Services.GetLogger<TopicClientApp>());
            return dependencyInjectionApp;
        }

        /// <summary>
        /// Runs the topic client app asynchronously with the provided cancellation token.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous run operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the application has not been built before running.</exception>
        public async Task RunAsync(CancellationToken cancellationToken)
        {
            try
            {
                await this._app.RunAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{nameof(TopicClientAppDependencyInjection)} runtime error: {ex.Message}");
            }
            finally
            {
                this._app.Dispose();
                ((IDisposable)this.Services).Dispose();
            }
        }

        /// <summary>
        /// Runs the topic client app asynchronously without a provided cancellation token.
        /// </summary>
        /// <returns>A task representing the asynchronous run operation.</returns>
        public async Task RunAsync()
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            await this.RunAsync(cancellationTokenSource.Token);
        }

        /// <summary>
        /// Runs the topic client app synchronously with the provided cancellation token.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        public void Run(CancellationToken cancellationToken)
        {
            this.RunAsync(cancellationToken).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Runs the topic client app synchronously without a provided cancellation token.
        /// </summary>
        public void Run()
        {
            this.RunAsync().GetAwaiter().GetResult();
        }

        /// <summary>
        /// Maps topic client handlers registered in the service collection to their respective topics.
        /// </summary>
        /// <returns>The updated <see cref="TopicClientAppDependencyInjection"/> instance.</returns>
        /// <exception cref="Exception">Thrown if a handler does not have a <see cref="TopicAttribute"/> or if duplicate topic handlers are found.</exception>
        public TopicClientAppDependencyInjection MapTopicClientHandlers()
        {
            var handlerTypes = this._services.GetTopicHandlerTypes();

            foreach (var handlerType in handlerTypes)
            {
                // Get topic attribute of handler
                var topic = handlerType.GetCustomAttribute<TopicAttribute>()?.Topic ?? throw new Exception($"Topic handler {handlerType.Name} does not have {nameof(TopicAttribute)} attribute");
                if (this._handlers.TryGetValue(topic, out var registeredHandler))
                {
                    throw new Exception($"Topic handlers {handlerType.Name} and {registeredHandler.Name} have duplicate value on parameter {nameof(TopicAttribute.Topic)} for {nameof(TopicAttribute)} attribute");
                }

                // Validate if handler has payload through generics and build accordingly or a "no payload" handler
                var baseType = handlerType.BaseType!;
                if (baseType.IsGenericType)
                {
                    // Get payload type
                    var schemaType = baseType.GetGenericArguments()[0];

                    // Create generic method SetTopicHandler<schemaType>
                    var setTopicHandlerMethod = typeof(TopicClientApp)
                     .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                     .First(m => m.Name == nameof(TopicClientApp.SetTopicHandler) && m.IsGenericMethodDefinition)
                     .MakeGenericMethod(schemaType);

                    // Create generic method GetTopicHandler<schemaType>
                    var getTopicHandlerMethod = typeof(TopicClientAppDependencyInjection)
                     .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
                     .First(m => m.Name == nameof(TopicClientAppDependencyInjection.GetTopicHandler) && m.IsGenericMethodDefinition)
                     .MakeGenericMethod(schemaType);

                    // Call dynamically built methods
                    var topicHandlerDelegate = getTopicHandlerMethod.Invoke(this, []);
                    setTopicHandlerMethod.Invoke(this._app, [topic, topicHandlerDelegate]);
                }
                else
                {
                    //Call "No Payload" handler setup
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
                using var scope = this.Services.CreateScope();
                var service = (TopicHandlerBase<T>)scope.ServiceProvider.GetRequiredService(this._handlers[consumeResult.Topic]);
                await service.Handle(consumeResult, cancellationToken);
            };
        }

        private Func<ConsumeResult<string, Event>, CancellationToken, Task> GetTopicHandler()
        {
            return async (consumeResult, cancellationToken) =>
            {
                using var scope = this.Services.CreateScope();
                var service = (TopicHandlerBase)scope.ServiceProvider.GetRequiredService(this._handlers[consumeResult.Topic]);
                await service.Handle(consumeResult, cancellationToken);
            };
        }
    }
}
