using Microsoft.AspNetCore.Mvc;
using WebAPI.DataTransferObjects;
using WebAPI.Handlers;
using WebAPI.Validators;

namespace WebAPI.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserHandler _userHandler;

        public UserController(
           IUserHandler userHandler
        )
        {
            this._userHandler = userHandler;
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddNewUser(AddNewUserDTO data)
        {
            var response = new APIResponse();
            response.Success = UserValidator.ValidateAddNewUser(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            return await this._userHandler.HandleAddNewUser(response, data);
        }
    }
}
