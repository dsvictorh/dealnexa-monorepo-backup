using Payments.Agents;
using Payments.Configurations;
using Payments.Services;
using Payments.Webhooks;
using Payments.Webhooks.EventHandlers;
using DealNexa.Net.Sdk.Service.Configuration.Provider;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Extensions;
using DealNexaLibs.Core.Utils;
using Mapster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var builder = TopicClientApp.CreateBuilder();

// GENERAL
AppInfo.Instance.SetApplicationSettingsFileName("appsettings");

var configuration = new AppSettingsLoader().LoadAndBuildConfiguration();
builder.Services.BindLoggingServices<App>(configuration);
builder.Services.Configure<StripeConfig>(configuration.GetSection("Stripe"));
builder.Services.Configure<Kafka>(configuration.GetSection("Kafka"));

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);
builder.Services.AddTopicClientHandlers();

// AGENTS
builder.Services.AddSingleton<IStripeClientAgent, StripeClientAgent>();

// SERVICES
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

// WEBHOOKS
builder.Services.AddScoped<IWebhookEventHandler, CustomerUpdatedHandler>();
builder.Services.AddScoped<IWebhookEventHandler, PaymentMethodAttachedHandler>();
builder.Services.AddScoped<IWebhookEventHandler, PaymentMethodDetachedHandler>();
builder.Services.AddScoped<IWebhookEventHandler, PaymentMethodUpdatedHandler>();
builder.Services.AddScoped<WebhookEventDispatcher>();

var consumerTopics = configuration.GetSection("Kafka:ConsumerTopics").Get<string[]>()!;
var producerTopics = configuration.GetSection("Kafka:ProducerTopics").Get<string[]>()!;
var app = builder.Build(consumerTopics, producerTopics);

app.MapTopicClientHandlers();

app.Run();
