namespace DealNexa.Sdk.Topic.Core
{
   public class TopicConfig
   {
      public string? Payload;
      public short Replication { get; set; } = TopicDefaultValues.DEFAULT_REPLICATION;
      public int Partitions { get; set; } = TopicDefaultValues.DEFAULT_PARTITIONS;
      public TopicConfigRetention Retention { get; set; } = new TopicConfigRetention();
      public TopicConfigCleanup Cleanup { get; set; } = new TopicConfigCleanup();
   }

   public class TopicConfigRetention
   {
      public long Ms { get; set; } = TopicDefaultValues.DEFAULT_RETENTION_MS;
      public long Bytes { get; set; } = TopicDefaultValues.DEFAULT_RETENTION_BYTES;
   }

   public class TopicConfigCleanup
   {
      public string Policy { get; set; } = TopicDefaultValues.DEFAULT_CLEANUP_POLICY;
   }
}
