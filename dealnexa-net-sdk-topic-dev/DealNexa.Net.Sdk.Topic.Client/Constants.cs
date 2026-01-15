namespace DealNexa.Net.Sdk.Topic.Client
{
    /// <summary>
    ///     Environment variable names.
    /// </summary>
    public static class TopicClientAppEnvironment
    {
        /// <summary>
        ///     Global network name for container communication.
        /// </summary>
        public const string GLOBAL_NETWORK = "GLOBAL_NETWORK";

        /// <summary>
        ///     Path to the schema registry JSON file.
        /// </summary>
        public const string GLOBAL_SCHEMA_REGISTRY_FILE = "GLOBAL_SCHEMA_REGISTRY_FILE";

        /// <summary>
        ///     Path to the topic registry JSON file.
        /// </summary>
        public const string GLOBAL_TOPIC_REGISTRY_FILE = "GLOBAL_TOPIC_REGISTRY_FILE";

        /// <summary>
        ///     Kafka cluster node hostname or name.
        /// </summary>
        public const string GLOBAL_KAFKA_NODES_NAME = "GLOBAL_KAFKA_NODES_NAME";

        /// <summary>
        ///     Total number of Kafka nodes in the cluster.
        /// </summary>
        public const string GLOBAL_KAFKA_NODES_COUNT = "GLOBAL_KAFKA_NODES_COUNT";

        /// <summary>
        ///     Port number for Kafka listener connections.
        /// </summary>
        public const string GLOBAL_KAFKA_NODES_LISTENER_PORT = "GLOBAL_KAFKA_NODES_LISTENER_PORT";
    }


}
