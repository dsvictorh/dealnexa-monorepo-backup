using BusinessLayer;
using Mapster;
using WebAPI;
using WebAPI.Constants;
using WebAPI.Handlers;

var builder = WebApplication.CreateBuilder(args);

//GENERAL
builder.Services.AddControllers()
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

           return HttpErrors.BadRequest(errors);
       };
   });

builder.Services.AddMapster();
builder.Services.AddBusinessLayer();

//HANDLERS
builder.Services.AddScoped<IUserHandler, UserHandler>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors(options =>
{
    options.WithOrigins(app.Configuration.GetSection("CORS:Origins").Get<string[]>()!)
           .WithMethods(app.Configuration.GetSection("CORS:Methods").Get<string[]>()!)
           .WithHeaders(app.Configuration.GetSection("CORS:Headers").Get<string[]>()!)
           .WithExposedHeaders(ResponseHeaders.ACCESS_TOKEN_EXPIRED);
});

app.UseExceptionHandler("/errors/500");
app.UseStatusCodePagesWithReExecute("/errors/{0}");

app.MapControllers();

app.Run();
