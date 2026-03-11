using ApiGateway;
using ApiGateway.Configurations;
using ApiGateway.Constants;
using ApiGateway.Extensions;
using ApiGateway.Handlers;
using ApiGateway.Middlewares;
using ApiGateway.ResponseManager;
using ApiGateway.Schemas;
using ApiGateway.Utils;
using ApiGateway.Workers;
using DealNexa.Net.Sdk.Service.Configuration.Provider;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexa.Net.Sdk.Topic.Client.Extensions;
using DealNexa.Net.Sdk.Topic.Core;
using DealNexaLibs.Core.Utils;
using Mapster;
using Meracq.Net.Sdk.Auth.Extensions;
using System.Text.Json;

var appName = $"{TopicClient.APP_KEY}-{Guid.NewGuid()}";
var builder = WebApplication.CreateBuilder(args);

//GENERAL
AppInfo.Instance.SetApplicationSettingsFileName("appsettings");

var configuration = new AppSettingsLoader().LoadAndBuildConfiguration();
builder.Services.BindLoggingServices<App>(configuration);
builder.Services.Configure<Jwt>(configuration.GetSection("JWT"));

builder.Services.AddControllers()
   .AddJsonOptions(options =>
   {
       options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
       options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
       options.JsonSerializerOptions.Converters.Add(new TrimmedStringConverter());
       options.JsonSerializerOptions.Converters.Add(new DateTimeConverter());
   })
   .ConfigureApiBehaviorOptions(options =>
   {
       options.SuppressMapClientErrors = true;
       options.InvalidModelStateResponseFactory = context =>
       {
           var errors = context.ModelState
                               .Where(ms => ms.Value!.Errors.Any() && ms.Key.StartsWith("$."))
                               .ToDictionary(
                                    ms => ms.Key.Replace("$.", ""),
                                    ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToList()
                               );

           return HttpResponses.BadRequest("An unexpected error has occurred", errors);
       };
   });

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);
builder.Services.AddOrganizationAuthorization("Name=MeracqMonolithDb");
builder.Services.AddSingleton<IResponseManager, ResponseManager>();

//HANDLERS
builder.Services.AddScoped<ISessionHandler, SessionHandler>();
builder.Services.AddScoped<IUserHandler, UserHandler>();
builder.Services.AddScoped<IOrganizationPaymentMethodHandler, OrganizationPaymentMethodHandler>();
builder.Services.AddScoped<IOrganizationCustomerHandler, OrganizationCustomerHandler>();

//PRODUCERS
builder.Services.AddTopicClientProducer<UserIdentifier>(appName);
builder.Services.AddTopicClientProducer<MfaInfo>(appName);
builder.Services.AddTopicClientProducer<UserCredentials>(appName);
builder.Services.AddTopicClientProducer<UserRegistration>(appName);
builder.Services.AddTopicClientProducer<UserUpdate>(appName);
builder.Services.AddTopicClientProducer<UserTokens>(appName);
builder.Services.AddTopicClientProducer<UserPassword>(appName);
builder.Services.AddTopicClientProducer<CustomerInfo>(appName);
builder.Services.AddTopicClientProducer<CustomerIdentifier>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodRegistration>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodFilter>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodIdentifier>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodReplacement>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodExpiration>(appName);
builder.Services.AddTopicClientProducer<WebhookPaymentMethod>(appName);

//CONSUMERS
builder.Services.AddTopicClientConsumer<GatewayResponse>(TopicClient.APP_KEY, appName, false, GatewayTopics.GATEWAY_RESPOND);

//WORKERS
builder.Services.AddHostedService<ResponseManagerWorker>();

var app = builder.Build();

app.UseCors(options =>
{
    options.WithOrigins(app.Configuration.GetSection("CORS:Origins").Get<string>()!.Split(","))
           .WithMethods(app.Configuration.GetSection("CORS:Methods").Get<string>()!.Split(","))
           .WithHeaders(app.Configuration.GetSection("CORS:Headers").Get<string>()!.Split(","));
});

app.UseExceptionHandler("/errors/500");
app.UseStatusCodePagesWithReExecute("/errors/{0}");

app.UseMiddleware<AuthorizeMiddleware>();
app.MapControllers();

app.Run();
