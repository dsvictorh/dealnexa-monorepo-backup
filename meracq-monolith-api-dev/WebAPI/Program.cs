using BusinessLayer;
using DealNexa.Net.Sdk.Service.Configuration.Provider;
using DealNexa.Net.Sdk.Service.Extensions;
using DealNexaLibs.Core.Utils;
using Mapster;
using Meracq.Net.Sdk.Auth.Extensions;
using WebApi;
using WebApi.Configurations;
using WebApi.Extensions;
using WebApi.Handlers;
using WebApi.Middlewares;
using WebApi.Utils;

var builder = WebApplication.CreateBuilder(args);

//GENERAL
AppInfo.Instance.SetApplicationSettingsFileName("appsettings");

var configuration = new AppSettingsLoader().LoadAndBuildConfiguration();
builder.Services.BindLoggingServices<App>(configuration);
builder.Services.Configure<Jwt>(configuration.GetSection("JWT"));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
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
                                    ms => ms.Key.Replace("$.", "").ToCamelCase(),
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
builder.Services.AddScoped<IDealMilestoneHandler, DealMilestoneHandler>();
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
app.MapControllers();

app.Run();
