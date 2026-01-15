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
        /// <param name="consumerTopics">Optional array of topics to be used by consumers. Default: empty.</param>
        /// <param name="producerTopics">Optional array of topics to be used by producers. Default: empty.</param>
        /// <returns>A configured <see cref="TopicClientAppDependencyInjection"/> instance.</returns>
        public TopicClientAppDependencyInjection Build(string[]? consumerTopics = null, string[]? producerTopics = null)
        {
            var app = TopicClientAppDependencyInjection.Build(consumerTopics, producerTopics, this.Services);
            return app;
        }
    }
}