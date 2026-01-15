using APIGateway.Attributes;
using APIGateway.DataTransferObjects;
using APIGateway.Handlers;
using APIGateway.Utils;
using APIGateway.Validators;
using Microsoft.AspNetCore.Mvc;

namespace APIGateway.Controllers
{
    [Route("sessions")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ISessionHandler _handler;

        public SessionController(
            ISessionHandler handler
        )
        {
            this._handler = handler;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> LogIn(UserCredentialsDto data, CancellationToken cancellationToken)
        { 
            var response = new ApiResponse();
            response.Success = UserCredentialsValidator.ValidateUserCredentials(data, response.Messages);

            if (!response.Success)
            { 
                return response;  
            }

            return await this._handler.HandleLogIn(response, data, cancellationToken); 
        }

        [HttpPost]
        [Route("mfa/{token}")]
        public async Task<ActionResult<ApiResponse>> StartMfa(string token, CancellationToken cancellationToken)
        { 
            var response = new ApiResponse();
            return await this._handler.HandleStartMfa(response, token, cancellationToken); 
        }

        [HttpPut]
        [Route("mfa/{token}")]
        public async Task<ActionResult<ApiResponse>> CompleteMfa(string token, MfaInfoDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = MfaInfoValidator.ValidateMfaInfo(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            return await this._handler.HandleCompleteMfa(response, token, data, cancellationToken);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResponse>> RefreshSession(CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            if (!HttpContext.Request.Headers.TryGetValue(RequestHeaders.REFRESH, out var header))
            {
                return HttpResponses.BadRequest(data: "Refresh token not present");
            }

            var refreshToken = header.ToString().Trim();

            if (string.IsNullOrEmpty(refreshToken))
            {
                return HttpResponses.BadRequest(data: "Refresh token is invalid");
            }

            return await _handler.HandleRefreshSession(response, refreshToken, cancellationToken);
        }
    }
}
