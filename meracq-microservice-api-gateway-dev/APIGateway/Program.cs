using ApiGateway;
using ApiGateway.Configurations;
using ApiGateway.Constants;
using ApiGateway.Handlers;
using ApiGateway.Middlewares;
using ApiGateway.ResponseManager;
using ApiGateway.Schemas;
using ApiGateway.Workers;
using DealNexa.Net.Sdk.Service.Configuration.Provider;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexa.Net.Sdk.Topic.Client.Extensions;
using DealNexa.Net.Sdk.Topic.Core;
using DealNexaLibs.Core.Utils;
using Mapster;
using Meracq.Net.Sdk.Auth.Extensions;

var appName = $"{TopicClient.APP_KEY}-{Guid.NewGuid()}";
var builder = WebApplication.CreateBuilder(args);

//GENERAL
AppInfo.Instance.SetApplicationSettingsFileName("appsettings");

var configuration = new AppSettingsLoader().LoadAndBuildConfiguration();
builder.Services.BindLoggingServices<App>(configuration);
builder.Services.Configure<Jwt>(configuration.GetSection("JWT"));

builder.Services.AddControllers()
   .AddJsonOptions(options => {
     options.JsonSerializerOptions.Converters.Add(new DateTimeConverter());
   })
   .ConfigureApiBehaviorOptions(options =>
   {
       options.SuppressMapClientErrors = true;
       options.InvalidModelStateResponseFactory = context =>
       {
           var errors = context.ModelState
                               .Where(ms => ms.Value!.Errors.Any())
                               .ToDictionary(
                                    ms => ms.Key,
                                    ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToList()
                               );

           return HttpResponses.BadRequest(errors);
       };
   });

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);
builder.Services.AddOrganizationAuthorization("Name=MeracqMonolithDb");
builder.Services.AddSingleton<IResponseManager, ResponseManager>();

//HANDLERS
builder.Services.AddScoped<ISessionHandler, SessionHandler>();
builder.Services.AddScoped<IUserHandler, UserHandler>();
builder.Services.AddScoped<IPaymentHandler, PaymentHandler>();

//PRODUCERS
builder.Services.AddTopicClientProducer<UserIdentifier>(appName);
builder.Services.AddTopicClientProducer<MfaInfo>(appName);
builder.Services.AddTopicClientProducer<UserCredentials>(appName);
builder.Services.AddTopicClientProducer<UserRegistration>(appName);
builder.Services.AddTopicClientProducer<UserUpdate>(appName);
builder.Services.AddTopicClientProducer<UserTokens>(appName);
builder.Services.AddTopicClientProducer<UserPassword>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodCreate>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodList>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodDelete>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodSetDefault>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodReplace>(appName);
builder.Services.AddTopicClientProducer<PaymentMethodEdit>(appName);
builder.Services.AddTopicClientProducer<WebhookReceive>(appName);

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
