using Auth.Agents;
using Auth.Constants;
using Auth.Models;
using Auth.Schemas;
using Auth0.AuthenticationApi.Models;
using Auth0.Core.Exceptions;
using Auth0.ManagementApi.Models;
using Mapster;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Auth0Config = Auth.Configurations.Auth0;

namespace Auth.Services
{
    public class ManagementApiService : IManagementApiService
    {
        private readonly IManagementApiClientAgent _managementApiClientAgent;
        private readonly ILogger<ManagementApiService> _logger;
        private readonly Auth0Config _auth0;

        public ManagementApiService(
            IManagementApiClientAgent managementApiClientAgent,
            ILogger<ManagementApiService> logger,
            IOptions<Auth0Config> auth0
        )
        {
            this._managementApiClientAgent = managementApiClientAgent;
            this._logger = logger;
            this._auth0 = auth0.Value;
        }

        public async Task<Auth0ServiceResponse> RegisterUser(UserRegistration data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse();

            try
            {
                var client = await _managementApiClientAgent.Client;
                var now = DateTime.UtcNow;

                var request = data.Adapt<UserCreateRequest>();
                request.EmailVerified = false;
                request.VerifyEmail = true;
                request.Connection = this._auth0.Realm;

                var user = await client.Users.CreateAsync(request, cancellationToken);
            }
            catch (ErrorApiException eaex)
            {
                response.Exception = eaex;
            }

            return response;
        }

        public async Task<Auth0ServiceResponse<UserAccountDto>> UpdateUser(UserAccount data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse<UserAccountDto>();

            try
            {
                var client = await _managementApiClientAgent.Client;
                var request = data.Adapt<UserUpdateRequest>();

                var user = await client.Users.UpdateAsync(data.UserId, request, cancellationToken);

                response.Data = user.Adapt<UserAccountDto>();
            }
            catch (ErrorApiException eaex)
            {
                response.Exception = eaex;
            }

            return response;
        }

        public async Task<Auth0ServiceResponse> UpdateUserPassword(UserPassword data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse();

            try
            {
                var client = await _managementApiClientAgent.Client;
                var request = data.Adapt<UserUpdateRequest>();

                await client.Users.UpdateAsync(data.UserId, request, cancellationToken);
            }
            catch (ErrorApiException eaex)
            {
                response.Exception = eaex;
            }

            return response;
        }

        public async Task<Auth0ServiceResponse> SendVerifyEmail(UserIdentifier data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse();

            try
            {
                var client = await this._managementApiClientAgent.Client;
                var request = data.Adapt<VerifyEmailJobRequest>();

                await client.Jobs.SendVerificationEmailAsync(request, cancellationToken);
            }
            catch (ErrorApiException eaex)
            {
                response.Exception = eaex;
            }

            return response;
        }
    }
}
