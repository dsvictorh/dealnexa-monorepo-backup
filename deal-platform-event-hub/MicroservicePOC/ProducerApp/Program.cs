using DealNexa.Sdk.Topic.Client;
using DealNexa.Sdk.Topic.Core;
using Microsoft.Extensions.Configuration;
using TopicsCore;

var projectRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..");
DotNetEnv.Env.Load(Path.Combine(projectRoot, ".env"));

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var topicRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE)!;
var topicRegistry = new TopicRegistry(topicRegistryFile);

var schemaRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE)!;
var schemaRegistry = new SchemaRegistry(schemaRegistryFile);

var producerTopics = configuration.GetSection("ProducerTopics").Get<string[]>()!;
var producers = schemaRegistry.GetAppProducers(topicRegistry, producerTopics);

var testProducer = new ClientProducer<Event<Test>>("ProducerApp");
var producer = new ClientProducer<Event>("ProducerApp");

while (true)
{ 
    await Task.WhenAll([
        testProducer.PostEventAsync("test1", Event.StartCorrelation(new Test { Prop1 = "Timestamp :" + DateTime.Now.ToString() })),
        testProducer.PostEventAsync("test2", Event.StartCorrelation(new Test { Prop1 = "Timestamp :" + DateTime.Now.ToString() })),
        producer.PostEventAsync("test3", Event.StartCorrelation())  
    ]);

    await Task.Delay(5000);
}


