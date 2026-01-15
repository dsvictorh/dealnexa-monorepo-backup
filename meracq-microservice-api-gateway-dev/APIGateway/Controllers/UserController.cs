using APIGateway.Attributes;
using APIGateway.DataTransferObjects;
using APIGateway.Handlers;
using APIGateway.Utils;
using APIGateway.Validators;
using Microsoft.AspNetCore.Mvc;

namespace APIGateway.Controllers
{
    [Route("users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserHandler _handler;

        public UserController(
            IUserHandler handler
        )
        {
            this._handler = handler;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> RegisterUser(UserRegistrationDto data, CancellationToken cancellationToken)
        { 
            var response = new ApiResponse();
            response.Success = UserRegistrationValidator.ValidateUserRegistration(data, response.Messages);

            if (!response.Success)
            { 
                return response;  
            }

            return await this._handler.HandleRegisterUser(response, data, cancellationToken);
        }

        [HttpPatch]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> UpdateUser(UserUpdateDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = UserUpdateValidator.ValidateUserUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (Claims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleUpdateUser(response, claims.UserId, data, cancellationToken);
        }

        [HttpPost]
        [Route("verify")]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> VerifyUser(CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            var claims = (Claims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleVerifyUser(response, claims.UserId, cancellationToken);
        }

        [HttpPost]
        [Route("reset-password")]
        public async Task<ActionResult<ApiResponse>> ResetUserPassword(UserIdentifierDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = UserIdentifierValidator.ValidateUserIdentifierEmail(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            return await this._handler.HandleResetUserPassword(response, data, cancellationToken);
        }
    }
}
