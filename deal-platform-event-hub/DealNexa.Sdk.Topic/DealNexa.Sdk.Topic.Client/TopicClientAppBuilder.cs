using Microsoft.Extensions.DependencyInjection;

namespace DealNexa.Sdk.Topic.Client
{
    public sealed class TopicClientAppBuilder
    {
        public IServiceCollection Services { get; }

        internal TopicClientAppBuilder()
        {
            this.Services = new ServiceCollection();
        }

        //TODO: Add non static Logger interface or specific class as param to feed to TopicClientAppDependencyInjection.
        //TODO: Logger nullable gracefully degrades to simply using Console.Writeline? Or do you want to force the logger as an interface?
        public TopicClientAppDependencyInjection Build(Dictionary<Type, string[]>? consumerSchemas = null, IEnumerable<Type>? producerSchemas = null)
        {
            var app = TopicClientAppDependencyInjection.Build(consumerSchemas, producerSchemas, this.Services);
            return app;
        }
    }
}
