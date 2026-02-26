using ApiGateway.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public interface IWebhookHandler
    {
        Task<ActionResult<ApiResponse>> HandleWebhookPaymentMethod(ApiResponse response, WebhookPaymentMethodDto data, CancellationToken cancellationToken);
    }
}
