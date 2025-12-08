namespace DealNexa.Sdk.Topic.Core
{
    public class TopicConfig
    {
        public string? Schema { get; set; }
        public short Replication { get; set; } = TopicConstants.DEFAULT_REPLICATION;
        public int Partitions { get; set; } = TopicConstants.DEFAULT_PARTITIONS;
        public TopicConfigRetention Retention { get; set; } = new TopicConfigRetention();
        public TopicConfigCleanup Cleanup { get; set; } = new TopicConfigCleanup();
    }

    public class TopicConfigRetention
    {
        public long Ms { get; set; } = TopicConstants.DEFAULT_RETENTION_MS;
        public long Bytes { get; set; } = TopicConstants.DEFAULT_RETENTION_BYTES;
    }

    public class TopicConfigCleanup
    {
        public string Policy { get; set; } = TopicConstants.DEFAULT_CLEANUP_POLICY;
    }
}
