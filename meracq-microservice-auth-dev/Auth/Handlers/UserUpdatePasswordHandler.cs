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
    [Topic(ConsumerTopics.USER_UPDATE_PASSWORD)]
    public class UserUpdatePasswordHandler : TopicHandlerBase<UserPassword>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IAuthenticationApiService _authenticationApiService;
        private readonly IManagementApiService _managementApiService;

        public UserUpdatePasswordHandler(
            ITopicClientApp topicClientApp,
            IAuthenticationApiService authenticationApiService,
            IManagementApiService managementApiService
        )
        {
            this._topicClientApp = topicClientApp;
            this._authenticationApiService = authenticationApiService;
            this._managementApiService = managementApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserPassword>> result, CancellationToken cancellationToken)

        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var serviceResponse = await this._managementApiService.UpdateUserPassword(data, cancellationToken);
            var gatewayResponse = await serviceResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                UserUpdatePasswordResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
