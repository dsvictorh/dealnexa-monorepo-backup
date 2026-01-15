using APIGateway.Attributes;
using APIGateway.Configurations;
using APIGateway.Enums;
using APIGateway.Utils;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text.Json;

using ClaimsAuthorization = APIGateway.Utils.Authorization;


namespace APIGateway.Middlewares
{
    public class AuthorizeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthorizeMiddleware> _logger;
        private readonly Jwt _jwt;

        private readonly ConfigurationManager<OpenIdConnectConfiguration> _configurationManager;

        public AuthorizeMiddleware(
            RequestDelegate next,
            ILogger<AuthorizeMiddleware> logger,
            IOptions<Jwt> jwt
        )
        {
            this._next = next;
            this._logger = logger;
            this._jwt = jwt.Value;

            var openIdUrl = $"{this._jwt.Issuer}.well-known/openid-configuration";
            this._configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                openIdUrl,
                new OpenIdConnectConfigurationRetriever(),
                new HttpDocumentRetriever { RequireHttps = true }
            );
        }

        public async Task Invoke(HttpContext context)
        {
            var endpoint = context.Features.Get<IEndpointFeature>()?.Endpoint;
            var authorize = endpoint?.Metadata.GetMetadata<AuthorizeAttribute>();
            var actionDescriptor = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();

            if (authorize != null)
            {
                if (!context.Request.Headers.TryGetValue(RequestHeaders.AUTHORIZATION, out StringValues header))
                {
                    SendResponse(context, HttpStatusCode.BadRequest, data: "Authorization header no present");
                    return;
                }

                var authorization = header.ToString().Trim();
                if (!authorization.StartsWith("Bearer"))
                {
                    SendResponse(context, HttpStatusCode.BadRequest, data: "Invalid access token");
                    return;
                }

                var chunks = authorization.Split(" ");
                if (chunks.Length != 2)
                {
                    SendResponse(context, HttpStatusCode.BadRequest, data: "Invalid access token");
                    return;
                }

                var token = chunks[1];
                try
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var validationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = this._jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = this._jwt.Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ConfigurationManager = this._configurationManager
                    };

                    var validationResult = await tokenHandler.ValidateTokenAsync(token, validationParameters);
                    var claimsDictionary = validationResult.Claims;
                    var claims = new Claims
                    {
                        UserId = (string)claimsDictionary["sub"],
                        Email = (string)claimsDictionary["user_email"],
                        EmailVerified = (bool)claimsDictionary["email_verified"],
                        Organizations = JsonSerializer.Deserialize<Dictionary<string, ClaimsOrganization>>((JsonElement)claimsDictionary["organizations"])!
                    };

                    var checkForPermission = !string.IsNullOrWhiteSpace(authorize.Permission);
                    if (checkForPermission)
                    {
                        if (!ClaimsAuthorization.RouteValues.TryGetValue(authorize.Entity, out var routeValue))
                        {
                            throw new KeyNotFoundException($"Key {authorize.Entity} does not have proper route value configured");
                        }

                        if (!context.Request.RouteValues.TryGetValue(routeValue, out var entityId))
                        {
                            var controller = actionDescriptor!.ControllerName;
                            var action = actionDescriptor.ActionName;
                            throw new KeyNotFoundException($"{controller}:{action} does no have a route value {routeValue}");
                        }

                        switch (authorize.Entity)
                        {
                            case AuthorizationEntity.Organization:
                                var organizationId = (string)entityId!;
                                if (!claims.Organizations.TryGetValue(organizationId, out var organization))
                                {
                                    SendResponse(context, HttpStatusCode.Forbidden);
                                    return;
                                }

                                if (claims.UserId != organization.OwnerId && checkForPermission && !organization.Permissions.Contains(authorize.Permission))
                                {
                                    SendResponse(context, HttpStatusCode.Forbidden);
                                    return;
                                }
                                break;
                        }

                    }

                    context.Items.Add(ClaimsAuthorization.CLAIMS_CONTEXT_KEY, claims);
                }
                catch (SecurityTokenExpiredException)
                {
                    SendResponse(context, HttpStatusCode.Unauthorized);
                    return;
                }
                catch (SecurityTokenSignatureKeyNotFoundException)
                {
                    this._logger.LogWarning(
                        "Token kid mismatch found. Failed rotation or forged token from IP Address: {ipAddress}",
                        context.Connection.RemoteIpAddress?.ToString() ?? "::Unknown IP::"
                    );
                    SendResponse(context, HttpStatusCode.Unauthorized, data: "Invalid access token");
                    return;
                }
                catch (SecurityTokenException)
                {
                    this._logger.LogWarning(
                        "Invalid token found. Failed rotation or forged token from IP Address: {ipAddress}",
                        context.Connection.RemoteIpAddress?.ToString() ?? "::Unknown IP::"
                    );
                    SendResponse(context, HttpStatusCode.Unauthorized, data: "Invalid access token");
                    return;
                }
                catch (Exception)
                {
                    throw;
                }
            }

            await this._next.Invoke(context);
        }

        private static async void SendResponse(HttpContext context, HttpStatusCode code, string? message = null, object? data = null)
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
