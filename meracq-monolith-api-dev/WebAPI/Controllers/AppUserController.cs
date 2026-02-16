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
    }
}
