using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.Logging;

namespace DealNexa.Net.Sdk.Topic.Client
{
    /// <summary>
    /// Configuration class for the app.
    /// </summary>
    public class TopicClientConfig
    {
        private static TopicClientConfig? _singleton;
        private readonly TopicRegistry _topicRegistry;
        private readonly SchemaRegistry _schemaRegistry;
        private readonly string _bootstrapServers;
        private readonly ILogger? _logger;

        /// <summary>
        /// Global topic registry instance.
        /// Initialized from environment variable GLOBAL_TOPIC_REGISTRY_FILE.
        /// </summary>
        public static TopicRegistry TopicRegistry
        {
            get
            {
                TopicClientConfig.ThrowIfNoSingleton(nameof(TopicClientConfig.TopicRegistry), "property");
                return TopicClientConfig._singleton!._topicRegistry;
            }
        }

        /// <summary>
        /// Global schema registry instance.
        /// Initialized from environment variable GLOBAL_SCHEMA_REGISTRY_FILE.
        /// </summary>
        public static SchemaRegistry SchemaRegistry
        {
            get
            {
                TopicClientConfig.ThrowIfNoSingleton(nameof(TopicClientConfig.SchemaRegistry), "property");
                return TopicClientConfig._singleton!._schemaRegistry;
            }
        }

        /// <summary>
        /// Bootstrap servers string.
        /// Constructed from GLOBAL_KAFKA_NODES_NAME, GLOBAL_KAFKA_NODES_COUNT, and GLOBAL_KAFKA_NODES_LISTENER_PORT.
        /// </summary>
        public static string BootstrapServers
        {
            get
            {
                TopicClientConfig.ThrowIfNoSingleton(nameof(TopicClientConfig.BootstrapServers), "property");
                return TopicClientConfig._singleton!._bootstrapServers;
            }
        }

        private TopicClientConfig(ILogger? logger = null)
        {
            var valid = true;
            this._logger = logger;

            // Load and validate global network.
            var globalNetwork = Environment.GetEnvironmentVariable(TopicClientAppEnvironment.GLOBAL_NETWORK);
            if (string.IsNullOrWhiteSpace(globalNetwork))
            {
                valid = false;
                this._logger?.LogError(
                    "Invalid {globalNetwork}.",
                    TopicClientAppEnvironment.GLOBAL_NETWORK
                );
            }

            // Load and validate schema registry file path.
            var globalSchemaRegistryFile = Environment.GetEnvironmentVariable(TopicClientAppEnvironment.GLOBAL_SCHEMA_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalSchemaRegistryFile))
            {
                valid = false;
                this._logger?.LogError(
                    "Invalid {globalSchemaRegistryFile}.",
                    TopicClientAppEnvironment.GLOBAL_SCHEMA_REGISTRY_FILE
                );
            }

            // Load and validate topic registry file path.
            var globalTopicRegistryFile = Environment.GetEnvironmentVariable(TopicClientAppEnvironment.GLOBAL_TOPIC_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalTopicRegistryFile))
            {
                valid = false;
                this._logger?.LogError(
                    "Invalid {globalTopicRegistryFile}.",
                    TopicClientAppEnvironment.GLOBAL_TOPIC_REGISTRY_FILE
                );
            }

            // Load and validate nodes name prefix.
            var globalKafkaNodesName = Environment.GetEnvironmentVariable(TopicClientAppEnvironment.GLOBAL_KAFKA_NODES_NAME);
            if (string.IsNullOrWhiteSpace(globalKafkaNodesName))
            {
                valid = false;
                this._logger?.LogError(
                    "Invalid {globalKafkaNodesName}.",
                    TopicClientAppEnvironment.GLOBAL_KAFKA_NODES_NAME
                );
            }

            // Load and validate nodes count.
            var globalKafkaNodesCountEnv = Environment.GetEnvironmentVariable(TopicClientAppEnvironment.GLOBAL_KAFKA_NODES_COUNT);
            if (!short.TryParse(globalKafkaNodesCountEnv, out short globalKafkaNodesCount))
            {
                valid = false;
                this._logger?.LogError(
                    "Invalid {globalKafkaNodesCount}.",
                    TopicClientAppEnvironment.GLOBAL_KAFKA_NODES_COUNT
                );
            }

            // Load and validate listener port.
            var globalKafkaNodesListenerPortEnv = Environment.GetEnvironmentVariable(TopicClientAppEnvironment.GLOBAL_KAFKA_NODES_LISTENER_PORT);
            if (!int.TryParse(globalKafkaNodesListenerPortEnv, out int globalKafkaNodesListenerPort))
            {
                valid = false;
                this._logger?.LogError(
                    "Invalid {globalKafkaNodesListenerPort}.",
                    TopicClientAppEnvironment.GLOBAL_KAFKA_NODES_LISTENER_PORT
                );
            }

            if (!valid)
            {
                throw new Exception($"Invalid {nameof(TopicClientConfig)} settings.");
            }

            this._topicRegistry = new TopicRegistry(globalTopicRegistryFile!, logger: logger);
            this._schemaRegistry = new SchemaRegistry(this._topicRegistry, globalSchemaRegistryFile!, logger);
            this._bootstrapServers =
                string.Join(",", Enumerable.Range(1, globalKafkaNodesCount)
                .Select(n => $"{globalKafkaNodesName}-{n}.{globalNetwork}:{globalKafkaNodesListenerPort}"));
        }

        /// <summary>
        /// Builds the singleton instance to be used in the system.
        /// </summary>
        /// <param name="logger">Optional logger for diagnostic output.</param>
        /// <exception cref="Exception">Thrown missing or invalid environment variables are found.</exception>
        public static void Build(ILogger? logger = null)
        {
            if (TopicClientConfig._singleton != null)
            {
                return;
            }

            TopicClientConfig._singleton = new TopicClientConfig(logger);
        }

        /// <summary>
        /// Prints the current configuration settings to the console.
        /// </summary>
        public static void PrintConfiguration()
        {
            TopicClientConfig.ThrowIfNoSingleton(nameof(TopicClientConfig.PrintConfiguration), "function");
            TopicClientConfig._singleton!._logger?.LogInformation("{nameOfTopicClientConfig} Settings:", nameof(TopicClientConfig));
            TopicClientConfig._singleton._logger?.LogInformation("{nameOfTopicRegistry}: Registry Loaded.", nameof(TopicClientConfig.TopicRegistry));
            TopicClientConfig._singleton._logger?.LogInformation("{nameOfSchemaRegistry}: Registry Loaded.", nameof(TopicClientConfig.SchemaRegistry));
            TopicClientConfig._singleton._logger?.LogInformation("{nameOfBoostrapServers}: {bootstrapServers}.", nameof(TopicClientConfig.BootstrapServers), TopicClientConfig.BootstrapServers);
        }

        private static void ThrowIfNoSingleton(string nameOf, string type)
        { 
            if (TopicClientConfig._singleton == null)
            {
                throw new InvalidOperationException($"{nameof(TopicClientConfig)} instance not built. Use {nameof(TopicClientConfig.Build)} function before using {nameOf} {type}.");
            }
        }
    }
}
