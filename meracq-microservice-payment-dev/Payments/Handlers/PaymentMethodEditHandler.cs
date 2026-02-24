using Payments.Constants;
using Payments.Schemas;
using Payments.Services;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Handlers
{
    [Topic(ConsumerTopics.PAYMENT_METHOD_EDIT)]
    public class PaymentMethodEditHandler : TopicHandlerBase<PaymentMethodEdit>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IPaymentService _paymentService;

        public PaymentMethodEditHandler(
            ITopicClientApp topicClientApp,
            IPaymentService paymentService
        )
        {
            this._topicClientApp = topicClientApp;
            this._paymentService = paymentService;
        }

        public override async Task Handle(ConsumeResult<string, Event<PaymentMethodEdit>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var editResponse = await this._paymentService.EditPaymentMethod(
                data.OrganizationId, data.PaymentMethodId, data.ExpMonth, data.ExpYear, cancellationToken);

            var gatewayResponse = await editResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                PaymentMethodEditResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
