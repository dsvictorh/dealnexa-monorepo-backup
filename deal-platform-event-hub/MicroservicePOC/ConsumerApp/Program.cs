using DealNexa.Sdk.Topic.Client;
using DealNexa.Sdk.Topic.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TopicsCore;

var projectRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..");
DotNetEnv.Env.Load(Path.Combine(projectRoot, ".env"));

Test test = new Test{ Prop1 = "test" };


var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var builder = TopicClientApp.CreateBuilder();

builder.Services.AddTopicClientHandlers();
builder.Services.AddSingleton<IConfiguration>(configuration);

var topicRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_TOPIC_REGISTRY_FILE)!;
var topicRegistry = new TopicRegistry(topicRegistryFile);

var schemaRegistryFile = Environment.GetEnvironmentVariable(TopicClientEnvironmentConstants.GLOBAL_SCHEMA_REGISTRY_FILE)!;
var schemaRegistry = new SchemaRegistry(schemaRegistryFile);

var consumerTopics = configuration.GetSection("ConsumerTopics").Get<string[]>()!;
var consumers = schemaRegistry.GetAppConsumers(topicRegistry, consumerTopics);

var app = builder.Build(consumers);

app.MapTopicClientHandlers();

app.Run();