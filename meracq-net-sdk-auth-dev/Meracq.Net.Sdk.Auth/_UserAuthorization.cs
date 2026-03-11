using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;

namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Implements user authorization logic by validating JWT tokens and enforcing
    /// organization, company, and verification-based access rules.
    /// </summary>
    public class UserAuthorization : IUserAuthorization
    {
        private readonly IAccessChecks _accessChecks;
        private readonly ILogger<UserAuthorization> _logger;

        /// <param name="accessChecks">Service used to evaluate organization and company access.</param>
        /// <param name="logger">Logger used for security and authorization events.</param>
        public UserAuthorization(
            IAccessChecks accessChecks,
            ILogger<UserAuthorization> logger
        )
        {
            this._accessChecks = accessChecks;
            this._logger = logger;
        }

        /// <summary>
        /// Authorizes execution of a controller action by validating the provided
        /// bearer token, extracting user claims, and enforcing authorization
        /// attributes against route values and access rules.
        /// </summary>
        /// <param name="context">Current HTTP request context.</param>
        /// <param name="routeValues">Resolved route values for the request.</param>
        /// <param name="controllerName">Target controller name.</param>
        /// <param name="actionName">Target action name.</param>
        /// <param name="validationParameters">Token validation parameters used to validate the security token.</param>
        /// <param name="authorizeOrganization">Optional organization-level authorization attribute.</param>
        /// <param name="authorizeOrganizationCompany">Optional company-level authorization attribute.</param>
        /// <param name="authorizeDeal">Optional deal-level authorization attribute.</param>
        /// <param name="authorize">Optional user authorization attribute.</param>
        /// <returns>
        /// A tuple containing resolved authorization claims on success, or an
        /// authorization error when validation or access checks fail.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when a controller action using an attribute is misconfigured and does not supply a required
        /// route value expected by it.
        /// </exception>
        public async Task<(UserAuthorizationClaims? claims, UserAuthorizationError? error)> AuthorizeController(
            HttpContext context,
            IReadOnlyDictionary<string, object?> routeValues,
            string controllerName,
            string actionName,
            TokenValidationParameters validationParameters,
            AuthorizeOrganizationAttribute? authorizeOrganization = null,
            AuthorizeOrganizationCompanyAttribute? authorizeOrganizationCompany = null,
            AuthorizeDealAttribute? authorizeDeal = null,
            AuthorizeAttribute? authorize = null)
        {
            if (authorizeOrganization == null
                && authorizeOrganizationCompany == null
                && authorizeDeal == null
                && authorize == null)
            {
                return (null, null);
            }

            //Validate the presence and format of the Authorization header
            if (!context.Request.Headers.TryGetValue(RequestHeaders.AUTHORIZATION, out StringValues authorizationHeader))
            {
                return (null, new UserAuthorizationError
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    UserMessage = "An error has occurred on the server",
                    SystemData = "Authorization header no present"
                });
            }

            var authorization = authorizationHeader.ToString().Trim();
            if (!authorization.StartsWith("Bearer"))
            {
                return (null, new UserAuthorizationError
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    UserMessage = "An error has occurred on the server",
                    SystemData = "Invalid access token"
                });
            }

            var chunks = authorization.Split(" ");
            if (chunks.Length != 2)
            {
                return (null, new UserAuthorizationError
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    UserMessage = "An error has occurred on the server",
                    SystemData = "Invalid access token"
                });
            }

            try
            {
                //Validate token
                var token = chunks[1];
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationResult = await tokenHandler.ValidateTokenAsync(token, validationParameters);
                if (!validationResult.IsValid)
                {
                    throw validationResult.Exception ?? new SecurityTokenException();
                }

                var claimsDictionary = validationResult.Claims;
                var authId = (string)claimsDictionary[ClaimTypes.NameIdentifier];
                var authName = (string)claimsDictionary["name"];
                var authEmail = (string)claimsDictionary[ClaimTypes.Email];
                var authVerified = (bool)claimsDictionary["email_verified"];

                //Validate verified user
                var allowUnverified = authorize?.AllowUnverified ?? false;
                if (!allowUnverified && !authVerified)
                {
                    return (null, new UserAuthorizationError
                    {
                        StatusCode = HttpStatusCode.Forbidden,
                        UserMessage = "You need to verify your email to perform this action"
                    });
                }

                var appUserId = await this._accessChecks.AccessAppUser(authId, authName, authEmail);
                if (!appUserId.HasValue)
                {
                    return (null, new UserAuthorizationError
                    {
                        StatusCode = HttpStatusCode.InternalServerError,
                        UserMessage = "An error has occurred on the server",
                        SystemData = $"Failed to set {nameof(appUserId)} in user authorization claims. Unable to create app user registry."
                    });
                }

                var claims = new UserAuthorizationClaims
                {
                    AuthId = authId,
                    AuthName = authName,
                    AuthEmail = authEmail,
                    AuthVerified = authVerified,
                    AppUserId = appUserId.Value
                };

                //Validate user deal access
                if (authorizeDeal != null)
                {
                    //Validate the presence and format of dealId in route parameters 
                    var routeHasDealId = routeValues.TryGetValue("dealId", out var dealIdValue);
                    if (!routeHasDealId || !long.TryParse(dealIdValue?.ToString() ?? string.Empty, out var dealId))
                    {
                        throw new ArgumentException($"Misconfigured controller: action {controllerName}.{actionName} requires route value 'dealId' of type long in order to use {nameof(AuthorizeDealAttribute)}");
                    }

                    //Check if user has the appropriate deal access to perform the action
                    var (valid, organizationId, organizationCompanyId, organizationAppUserId) = await this._accessChecks.AccessDeal(dealId, claims.AppUserId, (int)authorizeDeal.OrganizationRole, (int)authorizeDeal.OrganizationCompanyRole, (int)authorizeDeal.DealPermission);
                    if (!valid)
                    {
                        return (null, new UserAuthorizationError
                        {
                            StatusCode = HttpStatusCode.Forbidden,
                            UserMessage = "You are not allowed to perform this action"
                        });
                    }

                    claims.OrganizationAppUserId = organizationAppUserId;
                    claims.OrganizationId = organizationId;
                    claims.OrganizationCompanyId = organizationCompanyId;
                    claims.DealId = dealId;
                }
                //Validate user company access
                else if (authorizeOrganizationCompany != null)
                {
                    //Validate the presence and format of organizationId in route parameters 
                    var routeHasOrganizationId = routeValues.TryGetValue("organizationId", out var organizationIdValue);
                    if (!routeHasOrganizationId || !int.TryParse(organizationIdValue?.ToString() ?? string.Empty, out var organizationId))
                    {
                        throw new ArgumentException($"Misconfigured controller: action {controllerName}.{actionName} requires route value 'organizationId' of type long in order to use {nameof(AuthorizeOrganizationCompanyAttribute)}");
                    }

                    //Validate the presence and format of organizationCompanyId in route parameters 
                    var routeHasCompanyId = routeValues.TryGetValue("organizationCompanyId", out var organizationCompanyIdValue);
                    if (!routeHasCompanyId || !int.TryParse(organizationCompanyIdValue?.ToString() ?? string.Empty, out var organizationCompanyId))
                    {
                        throw new ArgumentException($"Misconfigured controller: action {controllerName}.{actionName} requires route value 'organizationCompanyId' of type long in order to use {nameof(AuthorizeOrganizationCompanyAttribute)}");
                    }

                    //Check if user has the appropriate company access to perform the action
                    var (valid, organizationAppUserId) = await this._accessChecks.AccessOrganizationCompany(organizationId, organizationCompanyId, claims.AppUserId, (int)authorizeOrganizationCompany.OrganizationRole, (int)authorizeOrganizationCompany.OrganizationCompanyRole);
                    if (!valid)
                    {
                        return (null, new UserAuthorizationError
                        {
                            StatusCode = HttpStatusCode.Forbidden,
                            UserMessage = "You are not allowed to perform this action"
                        });
                    }

                    claims.OrganizationAppUserId = organizationAppUserId;
                    claims.OrganizationId = organizationId;
                    claims.OrganizationCompanyId = organizationCompanyId;
                }
                //Validate user organization access
                else if (authorizeOrganization != null)
                {
                    //Validate the presence and format of organizationId in route parameters 
                    var routeHasOrganizationId = routeValues.TryGetValue("organizationId", out var organizationIdValue);
                    if (!routeHasOrganizationId || !int.TryParse(organizationIdValue?.ToString() ?? string.Empty, out var organizationId))
                    {
                        throw new ArgumentException($"Misconfigured controller: action {controllerName}.{actionName} requires route value 'organizationId' of type long in order to use {nameof(AuthorizeOrganizationAttribute)}");
                    }

                    //Check if user has the appropriate organization access to perform the action
                    var (valid, organizationAppUserId) = await this._accessChecks.AccessOrganization(organizationId, claims.AppUserId, (int)authorizeOrganization.OrganizationRole, authorizeOrganization.AllOrganization);
                    if (!valid)
                    {
                        return (null, new UserAuthorizationError
                        {
                            StatusCode = HttpStatusCode.Forbidden,
                            UserMessage = "You are not allowed to perform this action"
                        });
                    }

                    claims.OrganizationAppUserId = organizationAppUserId;
                    claims.OrganizationId = organizationId;
                }

                //Return claims for applications to safely use
                return (claims, null);
            }
            catch (SecurityTokenExpiredException)
            {
                return (null, new UserAuthorizationError
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    UserMessage = "Your session has expired"
                });
            }
            catch (SecurityTokenSignatureKeyNotFoundException)
            {
                this._logger.LogWarning(
                    "Token kid mismatch found. Failed rotation or forged token from IP Address: {ipAddress}",
                    context.Connection.RemoteIpAddress?.ToString() ?? "::Unknown IP::"
                );

                return (null, new UserAuthorizationError
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    UserMessage = "An error has occurred on the server",
                    SystemData = "Invalid access token"
                });
            }
            catch (SecurityTokenException)
            {
                this._logger.LogWarning(
                    "Invalid token found. Failed rotation or forged token from IP Address: {ipAddress}",
                    context.Connection.RemoteIpAddress?.ToString() ?? "::Unknown IP::"
                );

                return (null, new UserAuthorizationError
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    UserMessage = "An error has occurred on the server",
                    SystemData = "Invalid access token"
                });
            }
        }
    }
}
