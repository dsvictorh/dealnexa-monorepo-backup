using Auth.Models;
using Auth.Schemas;

namespace Auth.Services
{
    public interface IManagementApiService
    {
        public Task<Auth0ServiceResponse> RegisterUser(UserRegistration data, CancellationToken cancellationToken);
        public Task<Auth0ServiceResponse> UpdateUser(UserUpdate data, CancellationToken cancellationToken);
        public Task<Auth0ServiceResponse> UpdateUserPassword(UserPassword data, CancellationToken cancellationToken);
        public Task<Auth0ServiceResponse> SendVerifyEmail(UserIdentifier data, CancellationToken cancellationToken);
    }
}
