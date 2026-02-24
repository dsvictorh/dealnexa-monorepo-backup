using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;

namespace Meracq.Net.Sdk.Auth
{
    /// <summary>
    /// Defines the contract for authorization logic for validating user access to controllers
    /// and actions based on HTTP context, routing data, and token validation.
    /// </summary>
    public interface IUserAuthorization
    {
        /// <summary>
        /// Authorizes a controller action execution by evaluating the incoming
        /// HTTP context, route values, controller and action metadata, and
        /// authorization attributes against token validation rules.
        /// </summary>
        /// <param name="context">Current HTTP request context.</param>
        /// <param name="routeValues">Resolved route values for the request.</param>
        /// <param name="controllerName">Target controller name.</param>
        /// <param name="actionName">Target action name.</param>
        /// <param name="validationParameters">Token validation parameters used to validate the security token.</param>
        /// <param name="authorizeOrganization">Optional organization-level authorization attribute.</param>
        /// <param name="authorizeOrganizationCompany">Optional organization-company-level authorization attribute.</param>
        /// <param name="authorizeDeal">Optional deal-level authorization attribute.</param>
        /// <param name="authorize">Optional user authorization attribute.</param>
        /// <returns>
        /// A tuple containing resolved user authorization claims when successful,
        /// or an authorization error when authorization fails.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when a controller action using an attribute is misconfigured and does not supply a required
        /// route value expected by it.
        /// </exception>
        Task<(UserAuthorizationClaims? claims, UserAuthorizationError? error)> AuthorizeController(
            HttpContext context,
            IReadOnlyDictionary<string, object?> routeValues,
            string controllerName,
            string actionName,
            TokenValidationParameters validationParameters,
            AuthorizeOrganizationAttribute? authorizeOrganization = null,
            AuthorizeOrganizationCompanyAttribute? authorizeOrganizationCompany = null,
            AuthorizeDealAttribute? authorizeDeal = null,
            AuthorizeAttribute? authorize = null);
    }
}
