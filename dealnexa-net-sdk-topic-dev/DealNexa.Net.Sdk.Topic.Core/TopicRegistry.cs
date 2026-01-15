using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Core
{
    /// <summary>
    /// Loaded registered topics and temporary trashbin based on global json configuration files.
    /// </summary>
    public class TopicRegistry
    {
        private readonly ILogger? _logger;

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
        /// <param name="logger">Optional logger for diagnostic output. If set the registry will act in "verbose" mode.</param>
        public TopicRegistry(string topicRegistryFile, string? topicTrashbinFile = null, ILogger? logger = null)
        {
            this._logger = logger;

            // Read and deserialize the topic registry JSON file
            var topicRegistryJson = File.ReadAllText(topicRegistryFile);
            var topicRegistry = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(
                topicRegistryJson,
                Serialization.JsonSerializerOptions
            ) ?? throw new Exception("Topic registry file is not properly structured");

            this.RegisteredTopics = topicRegistry;

            // Print loaded registry
            this._logger?.LogInformation("Topic Registry Loaded:");
            foreach (var topic in this.RegisteredTopics)
            {
                // Print topic name and schema (or a default constant if schema is null)
                this._logger?.LogInformation(
                    "Topic '{key}' schema: {schema}.",
                    topic.Key,
                    topic.Value?.Schema ?? EventTypes.NO_PAYLOAD_TYPE_JSON_KEY
                );
            }

            // Read and deserialize the topic trashbin JSON file.
            if (!string.IsNullOrEmpty(topicTrashbinFile))
            {
                var topicsTrashbinJson = File.ReadAllText(topicTrashbinFile);
                var topicsTrashbin = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(
                    topicsTrashbinJson,
                    Serialization.JsonSerializerOptions
                ) ?? throw new Exception("Topic trashbin file is not properly structured");

                this.TopicTrashbin = topicsTrashbin;

                // Print loaded trashbin
                this._logger?.LogInformation("Topic Trashbin Loaded:");
                foreach (var topic in this.TopicTrashbin)
                {
                    this._logger?.LogInformation(
                        "Topic '{key}' schema: {schema}.",
                        topic.Key,
                        topic.Value?.Schema ?? EventTypes.NO_PAYLOAD_TYPE_JSON_KEY
                    );
                }
            }
        }
    }
}
