using ApiGateway.Constants;
using ApiGateway.DataTransferObjects;
using ApiGateway.Handlers;
using ApiGateway.Validators;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    [Route("organizations/{organizationId:int}/payment-methods")]
    [AuthorizeOrganization(OrganizationRoles.Admin)]
    [ApiController]
    public class OrganizationPaymentMethodController : ControllerBase
    {
        private readonly IOrganizationPaymentMethodHandler _handler;

        public OrganizationPaymentMethodController(
            IOrganizationPaymentMethodHandler handler
        )
        {
            this._handler = handler;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> ListPaymentMethods(int organizationId, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleListPaymentMethods(response, claims, cancellationToken);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> CreatePaymentMethod(int organizationId, PaymentMethodRegistrationDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = PaymentMethodRegistrationValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleCreatePaymentMethod(response, claims, data, cancellationToken);
        }

        [HttpPut("{paymentMethodId}/default")]
        public async Task<ActionResult<ApiResponse>> SetDefaultPaymentMethod(string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleSetDefaultPaymentMethod(response, claims, paymentMethodId, cancellationToken);
        }

        [HttpPut("{paymentMethodId}")]
        public async Task<ActionResult<ApiResponse>> ReplacePaymentMethod(string paymentMethodId, PaymentMethodReplacementDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = PaymentMethodReplacementValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleReplacePaymentMethod(response, claims, paymentMethodId, data, cancellationToken);
        }

        [HttpPatch("{paymentMethodId}")]
        public async Task<ActionResult<ApiResponse>> EditPaymentMethod(string paymentMethodId, PaymentMethodExpirationDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = PaymentMethodExpirationValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleEditPaymentMethod(response, claims, paymentMethodId, data, cancellationToken);
        }

        [HttpDelete("{paymentMethodId}")]
        public async Task<ActionResult<ApiResponse>> DeletePaymentMethod(string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleDeletePaymentMethod(response, claims, paymentMethodId, cancellationToken);
        }
    }
}
