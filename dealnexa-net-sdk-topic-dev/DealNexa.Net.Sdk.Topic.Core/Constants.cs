using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Core
{
    public static class TopicConstants
    {
        public const short DEFAULT_REPLICATION = 3;
        public const int DEFAULT_PARTITIONS = 1;
        public const long DEFAULT_RETENTION_MS = 604800000;
        public const long DEFAULT_RETENTION_BYTES = -1;
        public const string DEFAULT_CLEANUP_POLICY = "delete";
    }

    public static class EventConstants
    {
        public static readonly Type NoPayload = typeof(void);
        public static readonly string NO_PAYLOAD_TYPE_JSON_KEY = "__nopayload__";
    }

    public static class ConsumerConstants
    {
        public const short MAX_CONSUMER_FAILURES = 5;
    }

    public static class SerializationConstants
    {  
        public static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    }
}
