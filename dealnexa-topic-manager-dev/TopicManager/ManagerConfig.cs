using DealNexa.Net.Sdk.Topic.Core;

namespace DealNexa.TopicManager
{
    public static class ManagerConfig
    {
        public static TopicRegistry TopicRegistry { get; }
        public static SchemaRegistry SchemaRegistry { get; }
        public static bool RecreateMode { get; }
        public static short RecreateModeRetries { get; }
        public static string BootstrapServers { get; }

        static ManagerConfig()
        {
            var valid = true;

            var globalNetwork = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.GLOBAL_NETWORK);
            if (string.IsNullOrWhiteSpace(globalNetwork))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicManagerEnvironmentConstants.GLOBAL_NETWORK}.");
            }

            var globalSchemaRegistryFile = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalSchemaRegistryFile))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicManagerEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE}.");
            }

            var globalTopicRegistryFile = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE);
            if (string.IsNullOrWhiteSpace(globalTopicRegistryFile))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicManagerEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE}.");
            }

            var globalTrashbinConfigFile = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.GLOBAL_TOPIC_TRASHBIN_FILE);
            if (string.IsNullOrWhiteSpace(globalTrashbinConfigFile))
            {
                Console.WriteLine($"Empty {TopicManagerEnvironmentConstants.GLOBAL_TOPIC_TRASHBIN_FILE}. Ignoring trashbin settings...");
            }

            var globalKafkaNodesName = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.GLOBAL_KAFKA_NODES_NAME);
            if (string.IsNullOrWhiteSpace(globalKafkaNodesName))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicManagerEnvironmentConstants.GLOBAL_KAFKA_NODES_NAME}.");
            }

            var globalKafkaNodesCountEnv = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.GLOBAL_KAFKA_NODES_COUNT);
            if (!short.TryParse(globalKafkaNodesCountEnv, out short globalKafkaNodesCount))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicManagerEnvironmentConstants.GLOBAL_KAFKA_NODES_COUNT}.");
            }

            var recreateModeEnv = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.RECREATE_MODE);
            if (!bool.TryParse(recreateModeEnv, out bool recreateMode))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicManagerEnvironmentConstants.RECREATE_MODE}.");
            }

            var recreateModeRetriesEnv = Environment.GetEnvironmentVariable(TopicManagerEnvironmentConstants.RECREATE_MODE_RETRIES);
            if (!short.TryParse(recreateModeRetriesEnv, out short recreateModeRetries))
            {
                valid = false;
                Console.WriteLine($"Invalid {TopicManagerEnvironmentConstants.RECREATE_MODE_RETRIES}.");
            }

            if (!valid)
            {
                throw new Exception($"Invalid {nameof(ManagerConfig)} settings.");
            }

            ManagerConfig.TopicRegistry = new TopicRegistry(globalTopicRegistryFile!, globalTrashbinConfigFile);
            ManagerConfig.SchemaRegistry = new SchemaRegistry(ManagerConfig.TopicRegistry, globalSchemaRegistryFile!);
            ManagerConfig.BootstrapServers = string.Join(",", Enumerable.Range(1, globalKafkaNodesCount).Select(n => $"{globalKafkaNodesName}-{n}.{globalNetwork}"));
            ManagerConfig.RecreateMode = recreateMode;
            ManagerConfig.RecreateModeRetries = recreateModeRetries;
        }

        public static void PrintConfiguration()
        {
            Console.WriteLine($"{nameof(ManagerConfig)} Settings:");
            Console.WriteLine($"{nameof(ManagerConfig.TopicRegistry)}: Registry Loaded.");
            Console.WriteLine($"{nameof(ManagerConfig.SchemaRegistry)}: Registry Loaded.");
            Console.WriteLine($"{nameof(ManagerConfig.BootstrapServers)}: {ManagerConfig.BootstrapServers}.");
            Console.WriteLine($"{nameof(ManagerConfig.RecreateMode)}: {ManagerConfig.RecreateMode.ToString().ToLower()}.");
            Console.WriteLine($"{nameof(ManagerConfig.RecreateModeRetries)}: {ManagerConfig.RecreateModeRetries}.");
            Console.WriteLine();
        }
    }
}
