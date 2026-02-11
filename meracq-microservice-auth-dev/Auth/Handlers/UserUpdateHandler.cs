using Auth.Constants;
using Auth.Schemas;
using Auth.Services;
using Auth.Utils;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;
using Mapster;

namespace Auth.Handlers
{
    [Topic(ConsumerTopics.USER_UPDATE)]
    public class UserUpdateHandler : TopicHandlerBase<UserAccount>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IManagementApiService _managementApiService;

        public UserUpdateHandler(
            ITopicClientApp topicClientApp,
            IManagementApiService managementApiService
        )
        {
            this._topicClientApp = topicClientApp;
            this._managementApiService = managementApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserAccount>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var serviceResponse = await this._managementApiService.UpdateUser(data, cancellationToken);
            var gatewayResponse = await serviceResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                UserUpdateResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}

