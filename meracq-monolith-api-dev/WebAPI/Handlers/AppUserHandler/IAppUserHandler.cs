using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IAppUserHandler
    {
        Task<ActionResult<ApiResponse>> HandleListAppUsers(ApiResponse response, FilterAppUserDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateAppUserInfo(ApiResponse response, UserAuthorizationClaims claims);
        Task<ActionResult<ApiResponse>> HandleGetAppUser(ApiResponse response, UserAuthorizationClaims claims);
        Task<ActionResult<ApiResponse>> HandleUpdateAppUserUsername(ApiResponse response, UserAuthorizationClaims claims, UpdateAppUserUsernameDto data);
    }
}
