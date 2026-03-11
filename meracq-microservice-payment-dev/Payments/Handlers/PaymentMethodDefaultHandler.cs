using Payments.Constants;
using Payments.Schemas;
using Payments.Services;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Handlers
{
    [Topic(ConsumerTopics.PAYMENT_METHOD_DEFAULT)]
    public class PaymentMethodDefaultHandler : TopicHandlerBase<PaymentMethodIdentifier>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IPaymentService _paymentService;

        public PaymentMethodDefaultHandler(
            ITopicClientApp topicClientApp,
            IPaymentService paymentService
        )
        {
            this._topicClientApp = topicClientApp;
            this._paymentService = paymentService;
        }

        public override async Task Handle(ConsumeResult<string, Event<PaymentMethodIdentifier>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var setDefaultResponse = await this._paymentService.SetDefaultPaymentMethod(
                data, cancellationToken);

            var gatewayResponse = await setDefaultResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                PaymentMethodSetDefaultResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
