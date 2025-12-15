using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Core
{
    /// <summary>
    /// Loaded registered topics and temporary trashbin based on global json configuration files.
    /// </summary>
    public class TopicRegistry
    {
        /// <summary>
        /// Dictionary of registered topics keyed by topic name.
        /// </summary>
        public Dictionary<string, TopicConfig> RegisteredTopics { get; }

        /// <summary>
        /// Optional dictionary of topics moved to the trashbin, keyed by topic name.
        /// Default: null if no trashbin file is provided.
        /// </summary>
        public Dictionary<string, TopicConfig>? TopicTrashbin { get; }

        /// <param name="topicRegistryFile">Path to the JSON file containing registered topics.</param>
        /// <param name="topicTrashbinFile">Optional path to the JSON file containing trashed topics.</param>
        /// <param name="verbose">If true, prints detailed information on the configuration loaded.</param>
        public TopicRegistry(string topicRegistryFile, string? topicTrashbinFile = null, bool verbose = false)
        {
            // Read and deserialize the topic registry JSON file
            var topicRegistryJson = File.ReadAllText(topicRegistryFile);
            var topicRegistry = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(
                topicRegistryJson,
                SerializationConstants.JsonSerializerOptions
            ) ?? throw new Exception("Topic registry file is not properly structured");

            this.RegisteredTopics = topicRegistry;

            // Print loaded registry
            if (verbose)
            {
                Console.WriteLine("Topic Registry Loaded:");
                foreach (var topic in this.RegisteredTopics)
                {
                    // Print topic name and schema (or a default constant if schema is null)
                    Console.WriteLine($"Topic '{topic.Key}' schema: {topic.Value?.Schema ?? EventConstants.NO_PAYLOAD_TYPE_JSON_KEY}.");
                }
                Console.WriteLine();
            }

            // Read and deserialize the topic trashbin JSON file.
            if (!string.IsNullOrEmpty(topicTrashbinFile))
            {
                var topicsTrashbinJson = File.ReadAllText(topicTrashbinFile);
                var topicsTrashbin = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(
                    topicsTrashbinJson,
                    SerializationConstants.JsonSerializerOptions
                ) ?? throw new Exception("Topic trashbin file is not properly structured");

                this.TopicTrashbin = topicsTrashbin;

                // Print loaded trashbin
                if (verbose)
                {
                    Console.WriteLine("Topic Trashbin Loaded:");
                    foreach (var topic in this.TopicTrashbin)
                    {
                        Console.WriteLine($"Topic '{topic.Key}' schema: {topic.Value?.Schema ?? EventConstants.NO_PAYLOAD_TYPE_JSON_KEY}.");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}