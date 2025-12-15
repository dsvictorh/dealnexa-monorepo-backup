using DealNexa.Net.Sdk.Topic.Core;

namespace DealNexa.Net.Sdk.Topic.Client
{
    /// <summary>
    /// Static configuration class for the app.
    /// </summary>
    public static class TopicClientConfig
    {
        /// <summary>
        /// Global schema registry instance.
        /// Initialized from environment variable GLOBAL_SCHEMA_REGISTRY_FILE.
        /// </summary>
        public static SchemaRegistry SchemaRegistry { get; }

        /// <summary>
        /// Global topic registry instance.
        /// Initialized from environment variable GLOBAL_TOPIC_REGISTRY_FILE.
        /// </summary>
        public static TopicRegistry TopicRegistry { get; }

        /// <summary>
        /// Bootstrap servers string.
        /// Constructed from GLOBAL_KAFKA_NODES_NAME, GLOBAL_KAFKA_NODES_COUNT, and GLOBAL_KAFKA_NODES_LISTENER_PORT.
        /// </summary>
        public static string BootstrapServers { get; }

        /// <exception cref="Exception">
        /// Thrown missing or invalid environment variables are found.
        /// </exception>
        static TopicClientConfig()
        {
            var valid = true;

            // Load and validate schema registry file path.
            var globalSchemaRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalSchemaRegistryFile))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE}.");
            }

            // Load and validate topic registry file path.
            var globalTopicRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalTopicRegistryFile))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE}.");
            }

            // Load and validate nodes name prefix.
            var globalKafkaNodesName = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_NAME);
            if (string.IsNullOrWhiteSpace(globalKafkaNodesName))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_NAME}.");
            }

            // Load and validate nodes count.
            var globalKafkaNodesCountEnv = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_COUNT);
            if (!short.TryParse(globalKafkaNodesCountEnv, out short globalKafkaNodesCount))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_COUNT}.");
            }

            // Load and validate listener port.
            var globalKafkaNodesListenerPortEnv = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_LISTENER_PORT);
            if (!int.TryParse(globalKafkaNodesListenerPortEnv, out int globalKafkaNodesListenerPort))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_LISTENER_PORT}.");
            }

            if (!valid)
            {
                throw new Exception($"Invalid {nameof(TopicClientConfig)} settings.");
            }

            TopicClientConfig.SchemaRegistry = new SchemaRegistry(globalSchemaRegistryFile!, true);
            TopicClientConfig.TopicRegistry = new TopicRegistry(globalTopicRegistryFile!, verbose: true);
            TopicClientConfig.BootstrapServers =
                string.Join(",", Enumerable.Range(1, globalKafkaNodesCount)
                .Select(n => $"{globalKafkaNodesName}-{n}:{globalKafkaNodesListenerPort}"));
        }

        /// <summary>
        /// Prints the current configuration settings to the console.
        /// </summary>
        public static void PrintConfiguration()
        {
            Console.WriteLine($"{nameof(TopicClientConfig)} Settings:");
            Console.WriteLine($"{nameof(TopicClientConfig.SchemaRegistry)}: Registry Loaded.");
            Console.WriteLine($"{nameof(TopicClientConfig.TopicRegistry)}: Registry Loaded.");
            Console.WriteLine($"{nameof(TopicClientConfig.BootstrapServers)}: {TopicClientConfig.BootstrapServers}.");
            Console.WriteLine();
        }
    }
}