using Auth.Constants;
using Auth.Extensions;
using Auth.Models;
using Auth.Schemas;
using Auth0.AuthenticationApi;
using Auth0.AuthenticationApi.Models;
using Auth0.AuthenticationApi.Models.Mfa;
using Auth0.Core.Exceptions;
using Mapster;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

using Auth0Config = Auth.Configurations.Auth0;

namespace Auth.Services
{
    public class AuthenticationApiService : IAuthenticationApiService
    {
        private readonly AuthenticationApiClient _authenticationApiClient;
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthenticationApiService> _logger;
        private readonly Auth0Config _auth0;

        public AuthenticationApiService(
            AuthenticationApiClient authenticationApiClient,
            IHttpClientFactory httpClientFactory,
            ILogger<AuthenticationApiService> logger,
            IOptions<Auth0Config> auth0
        )
        {
            this._authenticationApiClient = authenticationApiClient;
            this._httpClient = httpClientFactory.CreateClient(HttpClients.AUTHENTICATION_API_CLIENT);
            this._logger = logger;
            this._auth0 = auth0.Value;
        }

        public async Task<Auth0ServiceResponse<TokenDataDto>> LogIn(UserCredentials data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse<TokenDataDto>();

            try
            {
                var token = await this._authenticationApiClient.GetTokenAsync(new ResourceOwnerTokenRequest
                {
                    Realm = this._auth0.Realm,
                    Scope = this._auth0.Scope,
                    Audience = this._auth0.Audience,
                    ClientId = this._auth0.ClientId,
                    ClientSecret = this._auth0.ClientSecret,
                    Username = data.Email,
                    Password = data.Password
                }, cancellationToken);

                response.Data = token.Adapt<TokenDataDto>();
            }
            catch (ErrorApiException eaex)
            {
                this._logger.LogApiError(eaex);
                response.Exception = eaex;
            }

            return response;
        }

        public async Task<Auth0ServiceResponse<MfaChallengeDto>> StartMfa(MfaInfo data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse<MfaChallengeDto>();

            try
            {
                var challenge = await this._authenticationApiClient.MfaChallenge(new MfaChallengeRequest
                {
                    ClientId = this._auth0.ClientId,
                    ClientSecret = this._auth0.ClientSecret,
                    ChallengeType = ChallengeTypes.OOB,
                    MfaToken = data.Token
                }, cancellationToken);

                response.Data = new MfaChallengeDto
                {
                    Token = data.Token,
                    Oob = challenge.OobCode
                };
            }
            catch (ErrorApiException eaex)
            {
                this._logger.LogApiError(eaex);
                response.Exception = eaex;
            }

            return response;
        }

        public async Task<Auth0ServiceResponse<TokenDataDto>> CompleteMfa(MfaInfo data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse<TokenDataDto>();

            var payload = new
            {
                grant_type = "http://auth0.com/oauth/grant-type/mfa-oob",
                scope = this._auth0.Scope,
                client_id = this._auth0.ClientId,
                client_secret = this._auth0.ClientSecret,
                mfa_token = data.Token,
                oob_code = data.Oob,
                binding_code = data.Code
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var auth0Response = await this._httpClient.PostAsync("token", requestContent, cancellationToken);

            if (!auth0Response.IsSuccessStatusCode)
            {
                var apiError = await ApiError.Parse(auth0Response);
                var exception = new ErrorApiException(auth0Response.StatusCode, apiError);
                this._logger.LogApiError(exception);
                response.Exception = exception;
                return response;
            }

            var responseContent = await auth0Response.Content.ReadAsStringAsync(cancellationToken);
            var tokenResponse = JsonConvert.DeserializeObject<AccessTokenResponse>(responseContent);
            response.Data = tokenResponse.Adapt<TokenDataDto>();

            return response;
        }

        public async Task SendResetPasswordEmail(UserIdentifier data, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(data.Email))
                {
                    this._logger.LogError("Malformed request: {userEmail} is required", nameof(data.Email));
                    return;
                }

                await this._authenticationApiClient.ChangePasswordAsync(new ChangePasswordRequest
                {
                    ClientId = this._auth0.ClientId,
                    Email = data.Email,
                    Connection = this._auth0.Realm
                }, cancellationToken);
            }
            catch (ErrorApiException eaex)
            {
                this._logger.LogApiError(eaex);
            }
        }

        public async Task<Auth0ServiceResponse<TokenDataDto>> RefreshSession(UserTokens data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse<TokenDataDto>();

            try
            {
                var token = await this._authenticationApiClient.GetTokenAsync(new RefreshTokenRequest
                {
                    ClientId = this._auth0.ClientId,
                    ClientSecret = this._auth0.ClientSecret,
                    RefreshToken = data.RefreshToken,

                }, cancellationToken);

                response.Data = token.Adapt<TokenDataDto>();
            }
            catch (ErrorApiException eaex)
            {
                this._logger.LogApiError(eaex);
                response.Exception = eaex;
            }

            return response;
        }
    }
}
