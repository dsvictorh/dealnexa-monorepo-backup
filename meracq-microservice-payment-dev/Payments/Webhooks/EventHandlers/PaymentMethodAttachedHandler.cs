using Microsoft.Extensions.Logging;
using Stripe;

namespace Payments.Webhooks.EventHandlers
{
    public class PaymentMethodAttachedHandler : IWebhookEventHandler
    {
        public string EventType => EventTypes.PaymentMethodAttached;

        private readonly ILogger<PaymentMethodAttachedHandler> _logger;

        public PaymentMethodAttachedHandler(ILogger<PaymentMethodAttachedHandler> logger)
        {
            this._logger = logger;
        }

        public Task HandleAsync(global::Stripe.Event stripeEvent, CancellationToken cancellationToken)
        {
            var paymentMethod = stripeEvent.Data.Object as PaymentMethod;
            if (paymentMethod == null) return Task.CompletedTask;

            this._logger.LogInformation("PaymentMethod attached: {PaymentMethodId}, Customer: {CustomerId}",
                paymentMethod.Id, paymentMethod.CustomerId);

            return Task.CompletedTask;
        }
    }
}
