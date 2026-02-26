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
    [Route("webhooks")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly IWebhookHandler _handler;

        public WebhookController(
            IWebhookHandler handler
        )
        {
            this._handler = handler;
        }

        [HttpPost("payment-methods")]
        public async Task<ActionResult<ApiResponse>> ReceiveWebhookPaymentMethod([FromBody] JsonElement json, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();

            if (!HttpContext.Request.Headers.TryGetValue("Stripe-Signature", out StringValues signature) || string.IsNullOrEmpty(signature))
            {
                return HttpResponses.BadRequest(data: "Missing Stripe-Signature header");
            }

            var data = new WebhookPaymentMethodDto { Json = json.GetRawText(), Signature = signature! };

            return await this._handler.HandleWebhookPaymentMethod(response, data, cancellationToken);
        }
    }
}
