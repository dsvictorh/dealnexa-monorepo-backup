using Microsoft.Extensions.DependencyInjection;

namespace DealNexa.Net.Sdk.Topic.Client.DependencyInjection
{
    /// <summary>
    /// Builder class for creating and configuring a <see cref="TopicClientAppDependencyInjection"/> instance.
    /// Provides access to the underlying <see cref="IServiceCollection"/>.
    /// </summary>
    public sealed class TopicClientAppBuilder
    {
        /// <summary>
        /// The service collection used to register dependencies for the topic client app.
        /// </summary>
        public IServiceCollection Services { get; }

        internal TopicClientAppBuilder()
        {
            this.Services = new ServiceCollection();
        }

        /// <summary>
        /// Builds a <see cref="TopicClientAppDependencyInjection"/> instance using the provided schema configurations.
        /// </summary>
        /// <param name="consumerSchemas">Optional dictionary mapping schema types to topics for consumers.</param>
        /// <param name="producerSchemas">Optional enumerable of schema types for producers.</param>
        /// <returns>A configured <see cref="TopicClientAppDependencyInjection"/> instance.</returns>
        public TopicClientAppDependencyInjection Build(Dictionary<Type, string[]>? consumerSchemas = null, IEnumerable<Type>? producerSchemas = null)
        {
            var app = TopicClientAppDependencyInjection.Build(consumerSchemas, producerSchemas, this.Services);
            return app;
        }
    }
}