using Payments.Agents;
using Payments.Constants;
using Payments.Schemas;
using Payments.Webhooks;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.Logging;
using Stripe;
using DealNexa.Net.Sdk.Topic.Client;

namespace Payments.Handlers
{
    [Topic(ConsumerTopics.PAYMENT_WEBHOOK_RECEIVE)]
    public class WebhookReceiveHandler : TopicHandlerBase<WebhookReceive>
    {
        private readonly IStripeClientAgent _stripeClientAgent;
        private readonly WebhookEventDispatcher _webhookEventDispatcher;
        private readonly ILogger<WebhookReceiveHandler> _logger;

        public WebhookReceiveHandler(
            IStripeClientAgent stripeClientAgent,
            WebhookEventDispatcher webhookEventDispatcher,
            ILogger<WebhookReceiveHandler> logger
        )
        {
            this._stripeClientAgent = stripeClientAgent;
            this._webhookEventDispatcher = webhookEventDispatcher;
            this._logger = logger;
        }

        public override async Task Handle(ConsumeResult<string, Event<WebhookReceive>> result, CancellationToken cancellationToken)
        {
            var data = result.Message.Value.Payload;

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    data.Json,
                    data.Signature,
                    this._stripeClientAgent.WebhookSecret);

                this._logger.LogInformation("Webhook event received: {EventType}, ID: {EventId}",
                    stripeEvent.Type, stripeEvent.Id);

                await this._webhookEventDispatcher.DispatchAsync(stripeEvent, cancellationToken);
            }
            catch (StripeException ex)
            {
                this._logger.LogError(ex, "Stripe webhook verification failed: {Message}", ex.Message);
            }
        }
    }
}
