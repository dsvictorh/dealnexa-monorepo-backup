using Auth.Agents;
using Auth.Extensions;
using Auth.Models;
using Auth.Schemas;
using Auth0.Core.Exceptions;
using Auth0.ManagementApi.Models;
using Mapster;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Auth0Config = Auth.Configurations.Auth0;

namespace Auth.Services
{
    public class ManagamentApiService : IManagementApiService
    {
        private readonly IManagementApiClientAgent _managementApiClientAgent;
        private readonly ILogger<ManagamentApiService> _logger;
        private readonly Auth0Config _auth0;

        public ManagamentApiService(
            IManagementApiClientAgent managementApiClientAgent,
            ILogger<ManagamentApiService> logger,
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

                this._logger.LogInformation(
                    "User '{email}' succesfully registered: {userId}.",
                    user.Email,
                    user.UserId
                );
            }
            catch (ErrorApiException eaex)
            {
                this._logger.LogApiError(eaex);
                response.Exception = eaex;
            }

            return response;
        }

        public async Task<Auth0ServiceResponse<UserAccountDto>> UpdateUser(UserAccount data, CancellationToken cancellationToken)
        {
            var response = new Auth0ServiceResponse<UserAccountDto>();

            try
            {
                if (string.IsNullOrEmpty(data.UserId))
                {
                    _logger.LogError("Malformed request: {nameOfUserId} is required", nameof(data.UserId));
                    return response;
                }

                var client = await _managementApiClientAgent.Client;
                var request = data.Adapt<UserUpdateRequest>();

                var user = await client.Users.UpdateAsync(data.UserId, request, cancellationToken);

                response.Data = user.Adapt<UserAccountDto>();

                _logger.LogInformation("User '{userId}' successfully updated.", data.UserId);

        }
            catch (ErrorApiException eaex)
            {
                _logger.LogApiError(eaex);
                response.Exception = eaex;
            }

            return response;
        }

        public async Task SendVerifyEmail(UserIdentifier data, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(data.UserId))
                {
                    this._logger.LogError("Malformed request: {nameOfUserId} is required", nameof(data.UserId));
                    return;
                }

                var client = await this._managementApiClientAgent.Client;
                var request = data.Adapt<VerifyEmailJobRequest>();

                await client.Jobs.SendVerificationEmailAsync(request, cancellationToken);
            }
            catch (ErrorApiException eaex)
            {
                this._logger.LogApiError(eaex);
            }
        }
    }
}
