using APIGateway.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

namespace APIGateway.Handlers
{
    public interface IUserHandler
    {
        Task<ActionResult<ApiResponse>> HandleRegisterUser(ApiResponse response, UserRegistrationDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleUpdateUser(ApiResponse response, string userId, UserUpdateDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleResetUserPassword(ApiResponse response, UserIdentifierDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleVerifyUser(ApiResponse response, string userId, CancellationToken cancellationToken);
    }
}
