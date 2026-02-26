using ApiGateway.Constants;
using ApiGateway.DataTransferObjects;
using ApiGateway.ResponseManager;
using ApiGateway.Schemas;
using DealNexa.Net.Sdk.Topic.Client.ClientProducer;
using DealNexa.Net.Sdk.Topic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public class WebhookHandler : IWebhookHandler
    {
        private readonly IClientProducer<Event<WebhookPaymentMethod>> _webhookReceiveProducer;
        private readonly IResponseManager _responseManager;

        public WebhookHandler(
            IClientProducer<Event<WebhookPaymentMethod>> webhookReceiveProducer,
            IResponseManager responseManager
        )
        {
            this._webhookReceiveProducer = webhookReceiveProducer;
            this._responseManager = responseManager;
        }

        public async Task<ActionResult<ApiResponse>> HandleWebhookPaymentMethod(ApiResponse response, WebhookPaymentMethodDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<WebhookPaymentMethod>();

            var e = Event.StartCorrelation(payload, respondToGateway: false);

            await this._webhookReceiveProducer.PostEventAsync(WebhookTopics.WEBHOOK_PAYMENT_METHOD, e, cancellationToken: cancellationToken);

            return HttpResponses.Response(response);
        }
    }
}
