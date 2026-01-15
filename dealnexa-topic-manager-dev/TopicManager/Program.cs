using Confluent.Kafka;
using Confluent.Kafka.Admin;
using DealNexa.Net.Sdk.Topic.Core;
using DealNexa.TopicManager;

//PROGRAM
Console.WriteLine("TOPIC MANAGER: STARTING");

try
{ 
    ManagerConfig.PrintConfiguration();
}
catch (Exception ex)
{ 
    var innerText = ex.InnerException != null ? $" (Inner Exception: {ex.InnerException.Message})" : string.Empty;
    Console.WriteLine($"MANAGER CONFIGURATION ERROR: {ex.Message}{innerText}.");
    Console.WriteLine($"TOPIC MANAGER: CANCELLED");
    return;
}

IAdminClient adminClient;
try
{
    adminClient = BuildAdminClient();
}
catch (Exception ex)
{
    Console.WriteLine($"ADMIN CLIENT ERROR: {ex.Message}.");
    Console.WriteLine($"TOPIC MANAGER: CANCELLED");
    return;
}

Console.WriteLine("TOPIC MANAGER: PROCESS TOPICS STARTING");
Console.WriteLine("======================================");
await ProcessTopics(adminClient);
Console.WriteLine();

await Task.Delay(TimeSpan.FromSeconds(1));

Console.WriteLine("TOPIC MANAGER: PROCESS TRASHBIN STARTING");
Console.WriteLine("========================================");
await ProcessTrashbin(adminClient);
Console.WriteLine();

Console.WriteLine("TOPIC MANAGER: FINISHED");

//PROCESSES
static async Task ProcessTopics(IAdminClient adminClient)
{
    try
    {
        var topics = ManagerConfig.TopicRegistry.RegisteredTopics;
        var configurationUpdateTopics = new Dictionary<string, TopicConfig>();
        var recreationTopics = new Dictionary<string, TopicConfig>();

        if (topics?.Count == 0)
        {
            throw new Exception("Topics configuration is empty.");
        }

        Console.WriteLine("Gathering metadata...");
        var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(10));
        var existingTopics = metadata.Topics.ToDictionary(t => t.Topic);

        foreach (var topicEntry in topics!)
        {
            var topic = topicEntry.Key;
            var topicConfig = topicEntry.Value;

            Console.WriteLine($"Processing topic '{topic}'...");
            Console.WriteLine($"Requested configuration:");
            PrintTopicConfiguration(topicConfig);

            try
            {
                ManagerConfig.SchemaRegistry.GetSchemaType(topicConfig.Schema);
            }
            catch (Exception)
            {
                Console.WriteLine($"Topic '{topic}' configuration has invalid schema type '{topicConfig.Schema ?? "[NO SCHEMA]"}'. Skipping to next topic...");
                continue;
            }

            if (!existingTopics.TryGetValue(topic, out TopicMetadata? existingTopic))
            {
                Console.WriteLine($"Topic '{topic}' does not exist. Preparing for creation...");
                await CreateTopic(topic, topicConfig, adminClient);
                Console.WriteLine();
            }
            else
            {
                var currentPartitions = existingTopic.Partitions;
                var currentReplication = currentPartitions[0].Replicas.Length;
                Console.WriteLine($"Topic '{topic}' already exists. Preparing for updating...");

                bool needsRecreate =
                   await UpdateTopicPartitions(topic, topicConfig, currentPartitions.Count, adminClient)
                   || CheckForReplicationMismatch(topic, topicConfig, currentReplication);

                if (needsRecreate)
                {
                    recreationTopics.Add(topic, topicConfig);
                }
                else
                {
                    configurationUpdateTopics.Add(topic, topicConfig);
                }
                Console.WriteLine();
            }
        }

        await UpdateTopicsConfiguration(configurationUpdateTopics, adminClient);
        Console.WriteLine();

        await RecreateTopics(recreationTopics, existingTopics, adminClient);
        Console.WriteLine();

    }
    catch (Exception ex)
    {
        var innerText = ex.InnerException != null ? $" (Inner Exception: {ex.InnerException.Message})" : string.Empty;
        Console.WriteLine($"PROCESS TOPICS ERROR: {ex.Message}{innerText}. Process terminated, skipping to next main process...");
    }
}

static async Task ProcessTrashbin(IAdminClient adminClient)
{
    try
    {
        var trashbin = ManagerConfig.TopicRegistry.TopicTrashbin;
        var deletionTopics = new List<string>();

        if (trashbin?.Count == 0)
        {
            Console.WriteLine("Topics trashbin is empty.");
            return;
        }

        Console.WriteLine("Gathering metadata...");
        var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(10));
        var existingTopics = metadata.Topics.ToDictionary(t => t.Topic);

        foreach (var topicEntry in trashbin!)
        {
            var topic = topicEntry.Key;
            var topicConfig = topicEntry.Value;

            Console.WriteLine($"Processing topic '{topic}'...");
            Console.WriteLine($"Latest documented configuration in trashbin:");
            PrintTopicConfiguration(topicConfig);
            if (!existingTopics.TryGetValue(topic, out TopicMetadata? existingTopic))
            {
                Console.WriteLine($"Topic '{topic}' does not exist in the current structure. Skipping deletion...");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine($"Queueing topic '{topic}' for deletion...");
                deletionTopics.Add(topic);
                Console.WriteLine();
            }
        }

        Console.WriteLine("IMPORTANT: Trashbin topics will be removed without waiting for queueus to be empty. Any pending operations will be lost...");
        await DeleteTopics([.. deletionTopics], adminClient);
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        var innerText = ex.InnerException != null ? $" (Inner Exception: {ex.InnerException.Message})" : string.Empty;
        Console.WriteLine($"PROCESS TRASHBIN ERROR: {ex.Message}{innerText}. Process terminated, skipping to next process...");
    }
}

//FUNCTIONS
#region CONFIG FUNCTIONS

static IAdminClient BuildAdminClient()
{
    var config = new AdminClientConfig { BootstrapServers = ManagerConfig.BootstrapServers };

    return new AdminClientBuilder(config).Build();
}

#endregion

#region PROCESS FUNCTIONS
static async Task<bool> UpdateTopicPartitions(string topic, TopicConfig topicConfig, int currentPartitions, IAdminClient adminClient)
{
    try
    {
        if (topicConfig.Partitions > currentPartitions)
        {
            Console.WriteLine($"Increasing partitions for topic '{topic}': {currentPartitions} -> {topicConfig.Partitions}...");
            await adminClient.CreatePartitionsAsync([
               new PartitionsSpecification { Topic = topic, IncreaseTo = topicConfig.Partitions }
            ]);
            Console.WriteLine($"Partitions increased succesfully.");
            return false;
        }
        else if (topicConfig.Partitions < currentPartitions)
        {
            Console.WriteLine($"Reduce partitions for topic '{topic}': {currentPartitions} -> {topicConfig.Partitions}. Action requires 'Recreate Mode'.");
            return true;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"DELETE TOPIC PARTITIONS ERROR - Failed to update partitions for topic '{topic}': {ex.Message}.");
        Console.WriteLine("Current action terminated. Process resuming...");
    }

    return false;
}

static bool CheckForReplicationMismatch(string topic, TopicConfig topicConfig, int currentReplication)
{
    if (currentReplication != topicConfig.Replication)
    {
        Console.WriteLine($"Replication mismatch for {topic}: {currentReplication} -> {topicConfig.Replication}. Action requires 'Recreate Mode'.");
        return true;
    }

    return false;
}

static async Task UpdateTopicsConfiguration(Dictionary<string, TopicConfig> topics, IAdminClient adminClient)
{
    if (topics.Count == 0)
    {
        Console.WriteLine("UPDATE TOPICS CONFIGURATION - No topics require configuration updates");
        return;
    }

    var configs = topics.Select(t =>
    {
        var topic = t.Key;
        var topicConfig = t.Value;

        var resource = new ConfigResource
        {
            Type = ResourceType.Topic,
            Name = topic
        };

        var config = new List<ConfigEntry>
       {
         new ConfigEntry { Name = "cleanup.policy", Value = topicConfig.Cleanup.Policy },
         new ConfigEntry { Name = "retention.ms", Value = topicConfig.Retention.Ms.ToString() },
         new ConfigEntry { Name = "retention.bytes", Value = topicConfig.Retention.Bytes.ToString() }
       };

        return new KeyValuePair<ConfigResource, List<ConfigEntry>>(resource, config);
    }).ToDictionary();

    var nameList = string.Join(",", topics.Select(t => t.Key).ToArray());

    try
    {
        Console.WriteLine($"Updating configuration for topics: {nameList}...");
        await adminClient.AlterConfigsAsync(configs);
        Console.WriteLine("Topic configurations updated successfully.");
    }
    catch (AlterConfigsException ex)
    {
        var updated = ex.Results
          .Where(r => r.Error.Code == ErrorCode.NoError)
          .Select(r => r.ConfigResource.Name);

        var failed = ex.Results
           .Where(r => r.Error.Code != ErrorCode.NoError)
           .Select(r => (r.ConfigResource.Name, r.Error.Reason));

        Console.WriteLine("Some topic configurations were not updated:");
        Console.WriteLine($"Deleted topics: {string.Join(", ", updated.DefaultIfEmpty("0"))}.");
        foreach (var (Name, Reason) in failed)
        {
            Console.WriteLine($"Failed to update topic '{Name}' configuration: {Reason}.");
        }
        Console.WriteLine("Current action terminated. Process resuming...");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"UPDATE TOPICS CONFIGURATION ERROR - Failed to update configuration for topics '{nameList}': {ex.Message}.");
        Console.WriteLine("Current action terminated. Process resuming...");
    }
}

static async Task RecreateTopics(Dictionary<string, TopicConfig> recreationTopics, Dictionary<string, TopicMetadata> existingTopics, IAdminClient adminClient)
{
    if (recreationTopics.Count == 0)
    {
        Console.WriteLine("RECREATE MODE - No topics require recreation");
        return;
    }

    if (!ManagerConfig.RecreateMode)
    {
        Console.WriteLine("RECREATE MODE - Recreate mode is off. The following topics will not be recreated:");
        PrintRecreationTopics(recreationTopics, existingTopics);
        return;
    }

    Console.WriteLine("RECREATE MODE - Recreate mode is on. The following topics will be recreated:");
    PrintRecreationTopics(recreationTopics, existingTopics);

    var recreationTasks = recreationTopics.Select(recreationTopic =>
    {
        var topic = recreationTopic.Key;
        var topicConfig = recreationTopic.Value;
        var existingTopic = existingTopics[topic];

        Console.WriteLine($"Queueing topic '{topic}' for recreation...");
        return RecreateTopic(topic, topicConfig, existingTopic, adminClient);
    }).ToList();

    await Task.WhenAll(recreationTasks);
}

static void PrintRecreationTopics(Dictionary<string, TopicConfig> recreationTopics, Dictionary<string, TopicMetadata> existingTopics)
{
    foreach (var recreationTopic in recreationTopics)
    {
        var topic = recreationTopic.Key;
        var topicConfig = recreationTopic.Value;
        var currentPartitions = existingTopics[topic].Partitions;
        var currentReplication = currentPartitions[0].Replicas.Length;
        Console.WriteLine($"Topic '{topic}' - Partitions: {currentPartitions.Count} -> {topicConfig.Partitions}, Replication: {currentReplication} -> {topicConfig.Replication}");
    }

    Console.WriteLine();
}

#endregion

#region TOPIC FUNCTIONS
static async Task CreateTopic(string topic, TopicConfig topicConfig, IAdminClient adminClient)
{
    try
    {
        Console.WriteLine($"Creating topic '{topic}'...");
        await adminClient.CreateTopicsAsync(
        [
           new TopicSpecification
         {
            Name = topic,
            NumPartitions = topicConfig.Partitions,
            ReplicationFactor = topicConfig.Replication,
            Configs = new Dictionary<string, string>
            {
               { "cleanup.policy", topicConfig.Cleanup.Policy },
               { "retention.ms", topicConfig.Retention.Ms.ToString() },
               { "retention.bytes", topicConfig.Retention.Bytes.ToString() }
            }
         }
        ]);
        Console.WriteLine($"Topic '{topic}' created successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"CREATE TOPIC ERROR - Failed to create topic '{topic}': {ex.Message}.");
        Console.WriteLine("Current action terminated. Process resuming...");
    }
}

static async Task<bool> DeleteTopic(string topic, IAdminClient adminClient)
{
    try
    {
        Console.WriteLine($"Delete topic '{topic}'...");
        await adminClient.DeleteTopicsAsync([topic]);
        Console.WriteLine($"Topic '{topic}' deleted successfully.");
    }
    catch (DeleteTopicsException dtex)
    {
        Console.WriteLine($"DELETE TOPIC ERROR - Failed to delete topic '{topic}': {dtex.Results[0].Error.Reason}.");
        Console.WriteLine("Current action terminated. Process resuming...");
        return false;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"DELETE TOPIC ERROR - Failed to delete topic '{topic}': {ex.Message}.");
        Console.WriteLine("Current action terminated. Process resuming...");
        return false;
    }

    return true;
}

static async Task DeleteTopics(string[] names, IAdminClient adminClient)
{
    var nameList = string.Join(", ", names);

    try
    {
        Console.WriteLine($"Deleting topics: {nameList}...");
        await adminClient.DeleteTopicsAsync(names);
        Console.WriteLine("Topics deleted successfully.");
    }
    catch (DeleteTopicsException dtex)
    {
        var deleted = dtex.Results
          .Where(r => r.Error.Code == ErrorCode.NoError)
          .Select(r => r.Topic);

        var unknown = dtex.Results
          .Where(r => r.Error.Code == ErrorCode.UnknownTopicOrPart)
          .Select(r => r.Topic);

        var failed = dtex.Results
          .Where(r => r.Error.Code != ErrorCode.NoError &&
                      r.Error.Code != ErrorCode.UnknownTopicOrPart)
          .Select(r => (r.Topic, r.Error.Reason));


        Console.WriteLine("Some topics were not deleted:");
        Console.WriteLine($"Deleted topics: {string.Join(", ", deleted.DefaultIfEmpty("0"))}.");
        Console.WriteLine($"Non-existing topics ignored: {string.Join(", ", unknown.DefaultIfEmpty("0"))}.");
        foreach (var (Topic, Reason) in failed)
        {
            Console.WriteLine($"Failed to delete topic '{Topic}': {Reason}.");
        }
        Console.WriteLine("Current action terminated. Process resuming...");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"DELETE TOPIC ERROR - Failed to delete topics '{nameList}': {ex.Message}.");
        Console.WriteLine("Current action terminated. Process resuming...");
    }
}

static async Task RecreateTopic(string topic, TopicConfig topicConfig, TopicMetadata existingTopic, IAdminClient adminClient)
{
    try
    {
        using var consumer = new ConsumerBuilder<Ignore, Ignore>(
            new ConsumerConfig
            {
                BootstrapServers = ManagerConfig.BootstrapServers,
                GroupId = "reconcile-drain-checker",
                EnableAutoCommit = false
            }
         ).Build();

        var retries = 0;
        bool empty;
        do
        {
            empty = true;
            foreach (var partition in existingTopic.Partitions)
            {
                var tp = new TopicPartition(topic, new Partition(partition.PartitionId));
                var offsets = consumer.QueryWatermarkOffsets(tp, TimeSpan.FromSeconds(5));

                if (offsets.High > offsets.Low)
                {
                    empty = false;
                    break;
                }
            }

            if (retries == ManagerConfig.RecreateModeRetries)
            {
                throw new Exception($"Maximum retries reached.");
            }

            if (!empty)
            {
                retries++;
                var seconds = retries * 5;
                Console.WriteLine($"Topic '{topic}' still has pending messages. Sleeping {seconds}s... (Retry {retries})");
                await Task.Delay(TimeSpan.FromSeconds(seconds));
            }
        } while (!empty);

        if (await DeleteTopic(topic, adminClient))
        {
            await CreateTopic(topic, topicConfig, adminClient);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"RECREATE TOPIC ERROR - Failed to recreate topic '{topic}': {ex.Message}.");
        Console.WriteLine("Current action terminated. Process resuming...");
    }
}

static void PrintTopicConfiguration(TopicConfig topicConfig)
{
    Console.WriteLine($"Schema: {topicConfig.Schema}");
    Console.WriteLine($"Partitions: {topicConfig.Partitions}");
    Console.WriteLine($"Replication: {topicConfig.Replication}");
    Console.WriteLine($"Retention:");
    Console.WriteLine($" - Ms: {topicConfig.Retention.Ms}");
    Console.WriteLine($" - Bytes: {topicConfig.Retention.Bytes}");
    Console.WriteLine($"Cleanup:");
    Console.WriteLine($" - Policy: {topicConfig.Cleanup.Policy}");
    Console.WriteLine();
}

#endregion
