using DealNexa.Net.Sdk.Topic.Client.ClientConsumer;
using DealNexa.Net.Sdk.Topic.Client.ClientProducer;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace DealNexa.Net.Sdk.Topic.Client.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IServiceCollection"/>.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Retrieves all registered topic handler types from the service collection.
        /// </summary>
        /// <param name="services">The service collection to inspect.</param>
        /// <returns>An enumerable of handler types implementing <see cref="TopicHandlerBase"/> or <see cref="TopicHandlerBase{T}"/>.</returns>
        public static IEnumerable<Type> GetTopicHandlerTypes(this IServiceCollection services)
        {
            return services
                     .Where(s => typeof(TopicHandlerBase).IsAssignableFrom(s.ServiceType) ||
                                 (
                                    s.ServiceType.BaseType?.IsGenericType ?? false &&
                                    s.ServiceType.BaseType.GetGenericTypeDefinition() == typeof(TopicHandlerBase<>)
                                 ))
                     .Select(s => s.ServiceType);
        }

        /// <summary>
        /// Registers all topic handler types found in the entry assembly into the service collection.
        /// </summary>
        /// <param name="services">The service collection to add handlers to.</param>
        /// <returns>The updated service collection.</returns>
        /// <exception cref="InvalidOperationException">Thrown if called outside an entry point project (no entry assembly).</exception>
        public static IServiceCollection AddTopicClientHandlers(this IServiceCollection services)
        {
            var runningApp = Assembly.GetEntryAssembly() ?? throw new InvalidOperationException($"{nameof(AddTopicClientHandlers)} cannot be called outside an entry point project (Assembly.GetEntryAssembly() returned null).");
            var handlerTypes = runningApp.GetTypes()
                .Where(t => !t.IsAbstract &&
                            t.BaseType != null &&
                            (
                                t.BaseType == typeof(TopicHandlerBase) ||
                                (
                                    t.BaseType.IsGenericType &&
                                    t.BaseType.GetGenericTypeDefinition() == typeof(TopicHandlerBase<>)
                                )
                            ));

            foreach (var handlerType in handlerTypes)
            {
                services.AddScoped(handlerType);
            }

            return services;
        }

        /// <summary>
        /// Registers a logger factory in the service collection.
        /// </summary>
        /// <param name="services">The service collection to add the logger factory to.</param>
        /// <param name="configure">Factory function to configure the logger factory.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddLoggerFactory(this IServiceCollection services, Func<ILoggerFactory> configure)
        {
            services.AddSingleton(configure());
            return services;
        }

        /// <summary>
        /// Registers a typed topic client consumer for events with a schema.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="services">The service collection to add the consumer to.</param>
        /// <param name="appKey">Application key used to group consumers for partition distribution.</param>
        /// <param name="appName">Application name used to identify the consumer.</param>
        /// <param name="useConcurrencyBag">Flag to activate concurrency bag for outside catching of async errors from consumer threads.</param>
        /// <param name="topics">Array of topics to consume.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTopicClientConsumer<T>(this IServiceCollection services, string appKey, string appName, bool useConcurrencyBag = true, params string[] topics) where T : Schema
        {
            services.AddSingleton<IClientConsumer<Event<T>>>(sp =>
            {
                TopicClientConfig.Build(sp.GetLogger<TopicClientConfig>());
                return new ClientConsumer<Event<T>>(appKey, appName, useConcurrencyBag, sp.GetLogger<ClientConsumer<Event<T>>>(), topics);
            });
            return services;
        }

        /// <summary>
        /// Registers a topic client consumer for events without a payload.
        /// </summary>
        /// <param name="services">The service collection to add the consumer to.</param>
        /// <param name="appKey">Application key used to group consumers for partition distribution.</param>
        /// <param name="appName">Application name used to identify the consumer.</param>
        /// <param name="useConcurrencyBag">Flag to activate concurrency bag for outside catching of async errors from consumer threads.</param>
        /// <param name="topics">Array of topics to consume.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTopicClientConsumer(this IServiceCollection services, string appKey, string appName, bool useConcurrencyBag = true, params string[] topics)
        {
            services.AddSingleton<IClientConsumer<Event>>(sp =>
            {
                TopicClientConfig.Build(sp.GetLogger<TopicClientConfig>());
                return new ClientConsumer<Event>(appKey, appName, useConcurrencyBag, sp.GetLogger<ClientConsumer<Event>>(), topics);
            });
            return services;
        }

        /// <summary>
        /// Registers a typed topic client producer for events with a schema.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="services">The service collection to add the producer to.</param>
        /// <param name="appName">Application name used to identify the producer.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTopicClientProducer<T>(this IServiceCollection services, string appName) where T : Schema
        {
            services.AddScoped<IClientProducer<Event<T>>>(sp =>
            {
               TopicClientConfig.Build(sp.GetLogger<TopicClientConfig>());
               return new ClientProducer<Event<T>>(appName, sp.GetLogger<ClientProducer<Event<T>>>());
            });
            return services;
        }

        /// <summary>
        /// Registers a topic client producer for events without a payload.
        /// </summary>
        /// <param name="services">The service collection to add the producer to.</param>
        /// <param name="appName">Application name used to identify the producer.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTopicClientProducer(this IServiceCollection services, string appName)
        {
            services.AddScoped<IClientProducer<Event>>(sp =>
            {
                TopicClientConfig.Build(sp.GetLogger<TopicClientConfig>());
                return new ClientProducer<Event>(appName, sp.GetLogger<ClientProducer<Event>>());
            });
            return services;
        }
    }
}
