using System.Text.Json;
using ApiGateway.Constants;
using ApiGateway.DataTransferObjects;
using ApiGateway.Handlers;
using ApiGateway.Validators;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;

namespace ApiGateway.Controllers
{
    [Route("payments")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentHandler _handler;

        public PaymentController(
            IPaymentHandler handler
        )
        {
            this._handler = handler;
        }

        [HttpPost("/organizations/{organizationId:int}/payment-methods")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> CreatePaymentMethod(int organizationId, PaymentMethodCreateDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = PaymentMethodCreateValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleCreatePaymentMethod(response, claims, data, cancellationToken);
        }

        [HttpGet("/organizations/{organizationId:int}/payment-methods")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> ListPaymentMethods(int organizationId, CancellationToken cancellationToken)
        {
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleListPaymentMethods(claims, cancellationToken);
        }

        [HttpDelete("/organizations/{organizationId:int}/payment-methods/{paymentMethodId}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> DeletePaymentMethod(int organizationId, string paymentMethodId, CancellationToken cancellationToken)
        {
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleDeletePaymentMethod(claims, paymentMethodId, cancellationToken);
        }

        [HttpPut("/organizations/{organizationId:int}/payment-methods/{paymentMethodId}/default")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> SetDefaultPaymentMethod(int organizationId, string paymentMethodId, CancellationToken cancellationToken)
        {
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleSetDefaultPaymentMethod(claims, paymentMethodId, cancellationToken);
        }

        [HttpPut("/organizations/{organizationId:int}/payment-methods/{paymentMethodId}/replace")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> ReplacePaymentMethod(int organizationId, string paymentMethodId, PaymentMethodReplaceDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = PaymentMethodReplaceValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleReplacePaymentMethod(response, claims, paymentMethodId, data, cancellationToken);
        }

        [HttpPatch("/organizations/{organizationId:int}/payment-methods/{paymentMethodId}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> EditPaymentMethod(int organizationId, string paymentMethodId, PaymentMethodEditDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = PaymentMethodEditValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleEditPaymentMethod(response, claims, paymentMethodId, data, cancellationToken);
        }

        [HttpPost("webhook")]
        public async Task<ActionResult<ApiResponse>> ReceiveWebhook([FromBody] JsonElement json, CancellationToken cancellationToken)
        {
            if (!HttpContext.Request.Headers.TryGetValue("Stripe-Signature", out StringValues signature) || string.IsNullOrEmpty(signature))
            {
                return HttpResponses.BadRequest(data: "Missing Stripe-Signature header");
            }

            var data = new WebhookReceiveDto { Json = json.GetRawText(), Signature = signature! };

            return await this._handler.HandleWebhookReceive(data, cancellationToken);
        }
    }
}
