using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DealNexa.Net.Sdk.Topic.Client.Extensions
{
    /// <summary>
    /// Provides extension methods for <see cref="IServiceProvider"/>.
    /// </summary>
    public static class ServiceProviderExtensions
    {
        /// <summary>
        /// Attempts to retrieve a logger instance from the service provider.
        /// Prefers a typed <see cref="ILogger{T}"/> for <see cref="TopicClientApp"/>,
        /// falling back to a generic <see cref="ILogger"/> if unavailable.
        /// </summary>
        /// <param name="provider">The service provider instance.</param>
        /// <returns>
        /// An <see cref="ILogger"/> instance if available; otherwise <c>null</c>.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="provider"/> is null.</exception>
        public static ILogger<T>? GetLogger<T>(this IServiceProvider provider)
        {
            var factory = provider.GetService<ILoggerFactory>();
            var logger = factory?.CreateLogger<T>();
            return logger;
        }
    }
}