using ApiGateway.Constants;
using ApiGateway.DataTransferObjects;
using ApiGateway.Handlers;
using ApiGateway.Validators;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApiGateway.Controllers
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

        [HttpPost]
        [Route("reset")]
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

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleUpdateUser(response, data, claims.AuthId, cancellationToken);
        }

        [HttpPatch]
        [Route("password")]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> UpdateUserPassword(UserPasswordDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = UserUpdatePasswordValidator.ValidateUserPassword(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleUpdateUserPassword(response, data, claims.AuthId, cancellationToken);
        }

        [HttpPost]
        [Route("verification")]
        [Authorize(true)]
        public async Task<ActionResult<ApiResponse>> VerifyUser(CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleVerifyUser(response, claims.AuthId, cancellationToken);
        }
    }
}
