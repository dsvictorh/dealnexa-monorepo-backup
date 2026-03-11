using BusinessLayer;
using BusinessLayer.Services;
using DealNexa.Net.Sdk.Service.Configuration.Provider;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexaLibs.Core.Utils;
using Mapster;
using Meracq.Net.Sdk.Auth.Extensions;
using System.Text.Json;
using WebApi;
using WebApi.Configurations;
using WebApi.Handlers;
using WebApi.Middlewares;
using WebApi.Utils;

var builder = WebApplication.CreateBuilder(args);

//GENERAL
AppInfo.Instance.SetApplicationSettingsFileName("appsettings");
var aspNetCoreEnv = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
if (!string.IsNullOrWhiteSpace(aspNetCoreEnv))
    AppInfo.Instance
        .SetEnableOverrideAllSettingsFile(true)
        .SetOverrideAllSettingsFileNameSuffix(aspNetCoreEnv.ToLower());

var configuration = new AppSettingsLoader().LoadAndBuildConfiguration();
builder.Logging.ClearProviders();
builder.Services.BindLoggingServices<App>(configuration);
builder.Services.Configure<Jwt>(configuration.GetSection("JWT"));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new DateTimeConverter());
        options.JsonSerializerOptions.Converters.Add(new TrimmedStringConverter());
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

           return HttpErrors.BadRequest("An unexpected error has occurred", errors);
       };
   });

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);
builder.Services.AddBusinessLayer();
builder.Services.AddOrganizationAuthorization("Name=MeracqMonolithDb");

//HANDLERS
builder.Services.AddScoped<IAppUserHandler, AppUserHandler>();
builder.Services.AddScoped<IDealHandler, DealHandler>();
builder.Services.AddScoped<IDealTaskHandler, DealTaskHandler>();
builder.Services.AddScoped<IOrganizationCompanyHandler, OrganizationCompanyHandler>();
builder.Services.AddScoped<IOrganizationCompanyMemberHandler, OrganizationCompanyMemberHandler>();
builder.Services.AddScoped<IOrganizationCompanyTeamHandler, OrganizationCompanyTeamHandler>();
builder.Services.AddScoped<IOrganizationTeamMemberHandler, OrganizationTeamMemberHandler>();
builder.Services.AddScoped<IOrganizationHandler, OrganizationHandler>();
builder.Services.AddScoped<IOrganizationMemberHandler, OrganizationMemberHandler>();
builder.Services.AddScoped<IOrganizationTeamHandler, OrganizationTeamHandler>();

var app = builder.Build();

app.UseCors(options =>
{
    options.WithOrigins(app.Configuration.GetSection("CORS:Origins").Get<string>()!.Split(","))
           .WithMethods(app.Configuration.GetSection("CORS:Methods").Get<string>()!.Split(","))
           .WithHeaders(app.Configuration.GetSection("CORS:Headers").Get<string>()!.Split(","));
});

app.UseExceptionHandler("/errors/500");
app.UseStatusCodePagesWithReExecute("/errors/{0}");

app.UseRouting(); 

app.UseMiddleware<AuthorizeMiddleware>();

app.MapGet("/health", async (IHealthService healthService) =>
{
    var result = await healthService.CheckHealthAsync();
    var statusCode = result.Status == "pass" ? 200 : 503;
    return Results.Json(result, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }, statusCode: statusCode);
});

app.MapControllers();

app.Run();
