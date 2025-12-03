using System.Text.Json;

namespace DealNexa.Sdk.Topic.Core
{
   public static class TopicRegistry
   {
      private static readonly JsonSerializerOptions _jsonSerializerOptions;

      public static Dictionary<string, TopicConfig> RegisteredTopics { get; }

      public static Dictionary<string, TopicConfig> TopicsTrashbin { get; }

      static TopicRegistry()
      { 
         string topicsConfigFile = Environment.GetEnvironmentVariable("TOPICS_CONFIG_FILE") ?? throw new Exception("TOPICS_CONFIG_FILE environment variable not found");
         string topicsTrashbinFile = Environment.GetEnvironmentVariable("TOPICS_TRASHBIN_FILE") ?? throw new Exception("TOPICS_TRASHBIN_FILE environment variable not found");

         TopicRegistry._jsonSerializerOptions = new JsonSerializerOptions
         {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
         };

         var topicsConfigJson = File.ReadAllText(topicsConfigFile);
         var topicsConfig = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(topicsConfigJson, TopicRegistry._jsonSerializerOptions) ?? throw new Exception("Topics config file is not properly structured");
         TopicRegistry.RegisteredTopics = topicsConfig;

         var topicsTrashbinJson = File.ReadAllText(topicsTrashbinFile);
         var topicsTrashbin = JsonSerializer.Deserialize<Dictionary<string, TopicConfig>>(topicsTrashbinJson, TopicRegistry._jsonSerializerOptions) ?? throw new Exception("Topics trashbin file is not properly structured");
         TopicRegistry.TopicsTrashbin = topicsTrashbin;
      }
   }
}
