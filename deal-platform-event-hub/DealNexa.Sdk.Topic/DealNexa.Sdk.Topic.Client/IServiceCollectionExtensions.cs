
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DealNexa.Sdk.Topic.Client
{
    public static class IServiceCollectionExtensions
    {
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
    }
}
