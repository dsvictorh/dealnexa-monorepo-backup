using Auth.Models;
using Auth.Schemas;

namespace Auth.Services
{
    public interface IAuthenticationApiService
    {
        public Task<Auth0ServiceResponse<TokenDataDto>> LogIn(UserCredentials data, CancellationToken cancellationToken);

        public Task<Auth0ServiceResponse<MfaChallengeDto>> StartMfa(MfaInfo data, CancellationToken cancellationToken);

        public Task<Auth0ServiceResponse<TokenDataDto>> CompleteMfa(MfaInfo data, CancellationToken cancellationToken);

        public Task<Auth0ServiceResponse> SendResetPasswordEmail(UserIdentifier data, CancellationToken cancellationToken);

        public Task<Auth0ServiceResponse<TokenDataDto>> RefreshSession(UserTokens data, CancellationToken cancellationToken);
    }
}
