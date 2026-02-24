using Microsoft.Extensions.Logging;
using Stripe;

namespace Payments.Webhooks.EventHandlers
{
    public class PaymentMethodUpdatedHandler : IWebhookEventHandler
    {
        public string EventType => EventTypes.PaymentMethodUpdated;

        private readonly ILogger<PaymentMethodUpdatedHandler> _logger;

        public PaymentMethodUpdatedHandler(ILogger<PaymentMethodUpdatedHandler> logger)
        {
            this._logger = logger;
        }

        public Task HandleAsync(global::Stripe.Event stripeEvent, CancellationToken cancellationToken)
        {
            var paymentMethod = stripeEvent.Data.Object as PaymentMethod;
            if (paymentMethod == null) return Task.CompletedTask;

            this._logger.LogInformation("PaymentMethod updated: {PaymentMethodId}", paymentMethod.Id);

            return Task.CompletedTask;
        }
    }
}
