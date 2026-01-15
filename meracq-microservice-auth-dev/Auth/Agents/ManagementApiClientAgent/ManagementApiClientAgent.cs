using Auth0.AuthenticationApi;
using Auth0.AuthenticationApi.Models;
using Auth0.ManagementApi;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

using Auth0Config = Auth.Configurations.Auth0;

namespace Auth.Agents
{
    public class ManagementApiClientAgent : IManagementApiClientAgent
    {
        public Task<ManagementApiClient> Client
        {
            get
            {
                if (this._tokenExpiry < DateTime.UtcNow.AddMinutes(5))
                {
                    this._logger.LogInformation("ManagementApiClient token expired: recreating client.");
                    this._managementApiClient = this.CreateClient();
                }

                return this._managementApiClient;
            }
        }

        private readonly AuthenticationApiClient _authenticationApiClient;
        private readonly ILogger<ManagementApiClientAgent> _logger;
        private readonly Auth0Config _auth0;

        private Task<ManagementApiClient> _managementApiClient;
        private DateTime _tokenExpiry;

        public ManagementApiClientAgent(
            AuthenticationApiClient authenticationApiClient,
            ILogger<ManagementApiClientAgent> logger,
            IOptions<Auth0Config> auth0
        )
        {
            this._authenticationApiClient = authenticationApiClient;
            this._auth0 = auth0.Value;
            this._logger = logger;
            
            this._managementApiClient = this.CreateClient();
        }

        private async Task<ManagementApiClient> CreateClient()
        {
            var credentials = await this._authenticationApiClient.GetTokenAsync(
                new ClientCredentialsTokenRequest
                {
                    ClientId = this._auth0.ClientId,
                    ClientSecret = this._auth0.ClientSecret,
                    Audience = $"https://{this._auth0.Domain}/api/v2/",
                }
            );

            var jwtHandler = new JwtSecurityTokenHandler();
            var jwt = jwtHandler.ReadJwtToken(credentials.AccessToken);
            this._tokenExpiry = jwt.ValidTo;

            return new ManagementApiClient(credentials.AccessToken, this._auth0.Domain);
        }

    }
}
