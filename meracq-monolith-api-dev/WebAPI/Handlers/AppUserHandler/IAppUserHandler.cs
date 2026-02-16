using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IAppUserHandler
    {
        Task<ActionResult<ApiResponse>> HandleListAppUsers(ApiResponse response, FilterAppUserDto data);
    }
}
