namespace DealNexa.Net.Sdk.Topic.Core
{
    /// <summary>
    /// Represents the configuration for a kafka topic registration.
    /// </summary>
    public class TopicConfig
    {
        /// <summary>
        /// Optional schema definition associated with the topic.
        /// Default: null (no schema).
        /// </summary>
        public string? Schema { get; set; }

        /// <summary>
        /// Number of partitions for the topic. Value is tied to active nodes and cannot be greater than the number of nodes.
        /// Default: TopicConstants.DEFAULT_PARTITIONS.
        /// </summary>
        public int Partitions { get; set; } = TopicConstants.DEFAULT_PARTITIONS;

        /// <summary>
        /// Replication factor for the topic. Each partition has replicas based on this value.
        /// Default: TopicConstants.DEFAULT_REPLICATION.
        /// </summary>
        public short Replication { get; set; } = TopicConstants.DEFAULT_REPLICATION;

        public TopicConfigRetention Retention { get; set; } = new TopicConfigRetention();

        public TopicConfigCleanup Cleanup { get; set; } = new TopicConfigCleanup();
    }

    /// <summary>
    /// Represents retention settings for a topic.
    /// </summary>
    public class TopicConfigRetention
    {
        /// <summary>
        /// Retention period of processed messages in milliseconds.
        /// Default: TopicConstants.DEFAULT_RETENTION_MS.
        /// </summary>
        public long Ms { get; set; } = TopicConstants.DEFAULT_RETENTION_MS;

        /// <summary>
        /// Maximum retention size in bytes. -1 is unlimited.
        /// Default: TopicConstants.DEFAULT_RETENTION_BYTES.
        /// </summary>
        public long Bytes { get; set; } = TopicConstants.DEFAULT_RETENTION_BYTES;
    }

    /// <summary>
    /// Represents cleanup settings for a topic.
    /// </summary>
    public class TopicConfigCleanup
    {
        /// <summary>
        /// Cleanup policy applied to the topic.
        /// Default: TopicConstants.DEFAULT_CLEANUP_POLICY.
        /// </summary>
        public string Policy { get; set; } = TopicConstants.DEFAULT_CLEANUP_POLICY;
    }
}