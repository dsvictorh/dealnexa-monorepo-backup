using ApiGateway.DataTransferObjects;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public interface IUserHandler
    {
        Task<ActionResult<ApiResponse>> HandleRegisterUser(ApiResponse response, UserRegistrationDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleUpdateUser(ApiResponse response, UserAuthorizationClaims claims, UserUpdateDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleUpdateUserPassword(ApiResponse response, UserAuthorizationClaims claims, UserPasswordDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleResetUserPassword(ApiResponse response, UserIdentifierDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleVerifyUser(ApiResponse response, UserAuthorizationClaims claims, CancellationToken cancellationToken);
    }
}
