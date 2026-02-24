using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [Route("app-users")]
    [ApiController]
    public class AppUserController : ControllerBase
    {
        private readonly IAppUserHandler _appUserHandler;

        public AppUserController(
           IAppUserHandler appUserHandler
        )
        {
            this._appUserHandler = appUserHandler;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> ListUserAppUsers([FromQuery] FilterAppUserDto data)
        {
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            return await this._appUserHandler.HandleListAppUsers(response, data);
        }

        [HttpGet]
        [Route("profile")]
        [Authorize(true)]
        public async Task<ActionResult<ApiResponse>> GetAppUser()
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._appUserHandler.HandleGetAppUser(response, claims);
        }

        [HttpPatch]
        [Authorize(true)]
        public async Task<ActionResult<ApiResponse>> UpdateAppUserInfo()
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._appUserHandler.HandleUpdateAppUserInfo(response, claims);
        }

        [HttpPatch]
        [Route("username")]
        [Authorize(true)]
        public async Task<ActionResult<ApiResponse>> UpdateAppUserUsername(UpdateAppUserUsernameDto data)
        {
            var response = new ApiResponse();
            response.Success = AppUserValidator.ValidateUpdateAppUserUsername(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._appUserHandler.HandleUpdateAppUserUsername(response, claims, data);
        }
    }
}
