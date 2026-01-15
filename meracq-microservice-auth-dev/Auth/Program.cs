using Auth.Agents;
using Auth.Configurations;
using Auth.Constants;
using Auth.Services;
using Auth0.AuthenticationApi;
using DealNexa.Net.Sdk.Service.Configuration.Provider;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Extensions;
using DealNexaLibs.Core.Utils;
using Mapster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Auth0Config = Auth.Configurations.Auth0;

var builder = TopicClientApp.CreateBuilder();

//GENERAL
AppInfo.Instance
    .SetApplicationSettingsFileName("appsettings")
    .SetSharedSettingsFileName("none")
    .SetCredentialSettingsFileName("none")
    .SetEnableOverrideAllSettingsFile(true);

var configuration = new AppSettingsLoader()
                        .LoadAndBuildConfiguration();

builder.Services.BindLoggingServices<App>(configuration);
builder.Services.Configure<Auth0Config>(configuration.GetSection("Auth0"));
builder.Services.Configure<Kafka>(configuration.GetSection("Kafka"));

builder.Services.AddMapster();
builder.Services.AddTopicClientHandlers();
builder.Services.AddHttpClient(HttpClients.AUTHENTICATION_API_CLIENT, client =>
{
    var domain = configuration.GetSection("Auth0:Domain").Get<string>()!;
    client.BaseAddress = new Uri($"https://{domain}/oauth/");
});

//CLIENTS/AGENTS
builder.Services.AddSingleton(new AuthenticationApiClient(configuration.GetSection("Auth0:Domain").Get<string>()!));
builder.Services.AddSingleton<IManagementApiClientAgent, ManagementApiClientAgent>();

//SERVICES
builder.Services.AddScoped<IAuthenticationApiService, AuthenticationApiService>();
builder.Services.AddScoped<IManagementApiService, ManagamentApiService>();

var consumerTopics = configuration.GetSection("Kafka:ConsumerTopics").Get<string[]>()!;
var producerTopics = configuration.GetSection("Kafka:ProducerTopics").Get<string[]>()!;
var app = builder.Build(consumerTopics, producerTopics);

app.MapTopicClientHandlers();

app.Run();
