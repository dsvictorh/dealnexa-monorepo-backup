using Auth.Models;
using Auth.Schemas;

namespace Auth.Services
{
    public interface IManagementApiService
    {
        public Task<Auth0ServiceResponse> RegisterUser(UserRegistration data, CancellationToken cancellationToken);
        public Task<Auth0ServiceResponse<UserAccountDto>> UpdateUser(UserAccount data, CancellationToken cancellationToken);
        public Task SendVerifyEmail(UserIdentifier data, CancellationToken cancellationToken);
    }
}
