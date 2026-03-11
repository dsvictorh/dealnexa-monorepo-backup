using Payments.Constants;
using Payments.Schemas;
using Payments.Services;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Handlers
{
    [Topic(ConsumerTopics.CUSTOMER_GET)]
    public class CustomerGetHandler : TopicHandlerBase<CustomerIdentifier>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly ICustomerService _customerService;

        public CustomerGetHandler(
            ITopicClientApp topicClientApp,
            ICustomerService customerService
        )
        {
            this._topicClientApp = topicClientApp;
            this._customerService = customerService;
        }

        public override async Task Handle(ConsumeResult<string, Event<CustomerIdentifier>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var getResponse = await this._customerService.GetCustomer(
                data.CustomerId, cancellationToken);

            var gatewayResponse = await getResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                CustomerGetResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
