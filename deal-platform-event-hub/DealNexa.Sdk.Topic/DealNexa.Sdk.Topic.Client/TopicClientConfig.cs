using DealNexa.Sdk.Topic.Core;

namespace DealNexa.Sdk.Topic.Client
{
    public static class TopicClientConfig
    {
        public static SchemaRegistry SchemaRegistry { get; }
        public static TopicRegistry TopicRegistry { get; }
        public static string BootstrapServers { get; }

        static TopicClientConfig()
        {
            var valid = true;

            var globalSchemaRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalSchemaRegistryFile))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE}.");
            }

            var globalTopicRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalTopicRegistryFile))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE}.");
            }

            var globalKafkaNodesName = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_NAME);
            if (string.IsNullOrWhiteSpace(globalKafkaNodesName))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_NAME}.");
            }

            var globalKafkaNodesCountEnv = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_COUNT);
            if (!short.TryParse(globalKafkaNodesCountEnv, out short globalKafkaNodesCount))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicClientEnvironmentConstants.GLOBAL_KAFKA_NODES_COUNT}.");
            }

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
            TopicClientConfig.BootstrapServers = string.Join(",", Enumerable.Range(1, globalKafkaNodesCount).Select(n => $"{globalKafkaNodesName}-{n}:{globalKafkaNodesListenerPort}"));
        }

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
