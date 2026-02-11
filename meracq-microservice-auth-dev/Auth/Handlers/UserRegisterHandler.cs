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
    [Topic(ConsumerTopics.USER_REGISTER)]
    public class UserRegisterHandler : TopicHandlerBase<UserRegistration>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IAuthenticationApiService _authenticationApiService;
        private readonly IManagementApiService _managementApiService;

        public UserRegisterHandler(
            ITopicClientApp topicClientApp,
            IAuthenticationApiService authenticationApiService,
            IManagementApiService managementApiService
        )
        {
            this._topicClientApp = topicClientApp;
            this._authenticationApiService = authenticationApiService;
            this._managementApiService = managementApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserRegistration>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var serviceResponse = await this._managementApiService.RegisterUser(data, cancellationToken);
            var gatewayResponse = await serviceResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                UserRegisterResponses.MessageCodes);

            if (gatewayResponse == null)
            {
                return;
            }

            if (gatewayResponse.Success)
            {
                var loginResponse = await this._authenticationApiService.LogIn(data.Adapt<UserCredentials>(), cancellationToken);
                if (loginResponse.Exception == null)
                {
                    gatewayResponse.Data = loginResponse.Data;
                }
                else
                {
                    gatewayResponse.Success = false;
                    gatewayResponse.Data = loginResponse.Exception.ApiError?.Error;
                }
            }

            var e = Event.ChainCorrelation(correlationId, gatewayResponse);
            await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
        }
    }
}
