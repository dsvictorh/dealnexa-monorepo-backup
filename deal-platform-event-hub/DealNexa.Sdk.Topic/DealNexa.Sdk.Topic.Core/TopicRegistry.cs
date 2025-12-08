using System.Text.Json;

namespace DealNexa.Sdk.Topic.Core
{
    public class TopicRegistry
    {
        public Dictionary<string, TopicConfig> RegisteredTopics { get; }
        public Dictionary<string, TopicConfig>? TopicTrashbin { get; }

        public TopicRegistry(string topicRegistryFile, string? topicTrashbinFile = null, bool verbose = false)
        {
            var topicRegistryJson = File.ReadAllText(topicRegistryFile);
            var topicRegistry = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(topicRegistryJson, SerializationConstants.JsonSerializerOptions) ?? throw new Exception("Topic registry file is not properly structured");
            this.RegisteredTopics = topicRegistry;

            if (verbose)
            {
                Console.WriteLine("Topic Registry Loaded:");
                foreach (var topic in this.RegisteredTopics)
                {
                    Console.WriteLine($"Topic '{topic.Key}' schema: {topic.Value?.Schema ?? EventConstants.NO_SCHEMA_TYPE_JSON_KEY}.");
                }
                Console.WriteLine();
            }

            if (!string.IsNullOrEmpty(topicTrashbinFile))
            {
                var topicsTrashbinJson = File.ReadAllText(topicTrashbinFile);
                var topicsTrashbin = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(topicsTrashbinJson, SerializationConstants.JsonSerializerOptions) ?? throw new Exception("Topic trashbin file is not properly structured");
                this.TopicTrashbin = topicsTrashbin;

                if (verbose)
                {
                    Console.WriteLine("Topic Trashbin Loaded:");
                    foreach (var topic in this.TopicTrashbin)
                    {
                        Console.WriteLine($"Topic '{topic.Key}' schema: {topic.Value?.Schema ?? EventConstants.NO_SCHEMA_TYPE_JSON_KEY}.");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}
