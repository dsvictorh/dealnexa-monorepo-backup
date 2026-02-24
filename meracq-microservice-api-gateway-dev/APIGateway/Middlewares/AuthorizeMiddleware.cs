using ApiGateway.Configurations;
using ApiGateway.Constants;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Net;

using ClaimsAuthorization = ApiGateway.Constants.Authorization;


namespace ApiGateway.Middlewares
{
    public class AuthorizeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Jwt _jwt;

        private readonly ConfigurationManager<OpenIdConnectConfiguration> _configurationManager;

        public AuthorizeMiddleware(
            RequestDelegate next,
            IOptions<Jwt> jwt
        )
        {
            this._next = next;
            this._jwt = jwt.Value;

            var openIdUrl = $"{this._jwt.Issuer}.well-known/openid-configuration";
            this._configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                openIdUrl,
                new OpenIdConnectConfigurationRetriever(),
                new HttpDocumentRetriever { RequireHttps = true }
            );
        }

        public async Task Invoke(HttpContext context, IUserAuthorization userAuthorization)
        {
            var endpoint = context.Features.Get<IEndpointFeature>()?.Endpoint;
            var action = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();

            if (action != null)
            { 
                var authorizeOrganization = endpoint!.Metadata.GetMetadata<AuthorizeOrganizationAttribute>();
                var authorizeOrganizationCompany = endpoint.Metadata.GetMetadata<AuthorizeOrganizationCompanyAttribute>();
                var authorizeDeal = endpoint.Metadata.GetMetadata<AuthorizeDealAttribute>();
                var authorize = endpoint.Metadata.GetMetadata<AuthorizeAttribute>();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = this._jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = this._jwt.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(this._jwt.ClockSkew),
                    ConfigurationManager = this._configurationManager
                };

                try
                {
                    var (claims, error) = await userAuthorization.AuthorizeController(
                        context,
                        context.Request.RouteValues,
                        action.ControllerName,
                        action.ActionName,
                        validationParameters,
                        authorizeOrganization,
                        authorizeOrganizationCompany,
                        authorizeDeal,
                        authorize
                    );

                    if (error != null)
                    {
                        AuthorizeMiddleware.SendErrorResponse(context, error.StatusCode, error.UserMessage, error.SystemData);
                        return;
                    }

                    if (claims != null)
                    {
                        context.Items.Add(ClaimsAuthorization.CLAIMS_CONTEXT_KEY, claims);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }

            await this._next.Invoke(context);
        }

        private static async void SendErrorResponse(HttpContext context, HttpStatusCode code, string? message = null, object? data = null)
        {
            ApiResponse response = new()
            {
                Success = false,
                StatusCode = code,
                Data = data
            };

            if (!string.IsNullOrEmpty(message))
            {
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [message]);
            }

            context.Response.StatusCode = (int)code;
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
