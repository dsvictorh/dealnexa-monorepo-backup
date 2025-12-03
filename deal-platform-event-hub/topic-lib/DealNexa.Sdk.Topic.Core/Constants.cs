namespace DealNexa.Sdk.Topic.Core
{
   public static class TopicDefaultValues
   {
      public const short DEFAULT_REPLICATION = 3;
      public const int DEFAULT_PARTITIONS = 1;
      public const long DEFAULT_RETENTION_MS = 604800000;
      public const long DEFAULT_RETENTION_BYTES = -1;
      public const string DEFAULT_CLEANUP_POLICY = "delete";
   }

   public static class EventTypes
   {
      public static Type NoPayloadEventKey = typeof(void);
   }
}
