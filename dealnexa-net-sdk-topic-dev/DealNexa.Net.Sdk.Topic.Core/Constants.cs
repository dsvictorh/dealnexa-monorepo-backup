using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Core
{
    /// <summary>
    ///     Default configuration values for topics.
    /// </summary>
    public static class TopicConfigDefaults
    {
        /// <summary>
        ///     Default replication factor for topics.
        /// </summary>
        public const short DEFAULT_REPLICATION = 1;

        /// <summary>
        ///     Default number of partitions for topics.
        /// </summary>
        public const int DEFAULT_PARTITIONS = 1;

        /// <summary>
        ///     Default retention time in milliseconds (1 hour).
        /// </summary>
        public const long DEFAULT_RETENTION_MS = 3600000;

        /// <summary>
        ///     Default retention size in bytes (-1 for unlimited).
        /// </summary>
        public const long DEFAULT_RETENTION_BYTES = -1;

        /// <summary>
        ///     Default cleanup policy for topics.
        /// </summary>
        public const string DEFAULT_CLEANUP_POLICY = "delete";
    }

    /// <summary>
    ///     Constants related to event payloads and schemas.
    /// </summary>
    public static class EventTypes
    {
        /// <summary>JSON key used for events without a schema.</summary>
        public const string NO_PAYLOAD_TYPE_JSON_KEY = "__nopayload__";

        /// <summary>Type representing events with no payload.</summary>
        public static readonly Type NoPayload = typeof(void);
    }

    /// <summary>
    ///     Constants for consumer behavior and limits.
    /// </summary>
    public static class Consumer
    {
        /// <summary>Maximum number of consecutive failures before stopping a consumer.</summary>
        public const short MAX_CONSUMER_FAILURES = 5;
    }

    /// <summary>
    ///     Serialization configuration constants.
    /// </summary>
    public static class Serialization
    {
        private static readonly JsonSerializerOptions _jsonSerializerOptions;

        static Serialization()
        {
            Serialization._jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            _jsonSerializerOptions.Converters.Add(new DateTimeConverter());
        }

        /// <summary>JSON serializer options with camelCase naming policy.</summary>
        public static JsonSerializerOptions JsonSerializerOptions {
            get
            {
                return Serialization._jsonSerializerOptions;
            }
        }
    }
}
