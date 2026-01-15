using Auth.Constants;
using Auth.Schemas;
using Auth.Services;
using Auth.Utils;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;
using Mapster;
using System.Net;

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
            if (serviceResponse.Exception != null && respondToGateway)
            {
                var exception = serviceResponse.Exception;
                var code = exception.ApiError?.Error;
                var statusCode = exception.StatusCode;
                var payload = new GatewayResponse
                {
                    Success = false,
                    Data = code
                };

                payload.Messages.Add(ErrorClientSources.ERROR_CLIENT_SOURCE_KEY, [ErrorClientSources.MANAGEMENT_API_SOURCE]);

                if (code != null
                    && UserRegisterResponses.Codes.TryGetValue(statusCode, out var codes)
                    && codes.TryGetValue(code, out var error))
                {
                    payload.StatusCode = statusCode;
                    payload.Messages.Add(error.key, error.messages);
                }

                var e = Event.ChainCorrelation(correlationId, payload);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
                return;
            }

            if (respondToGateway)
            {
                var loginResponse = await this._authenticationApiService.LogIn(data.Adapt<UserCredentials>(), cancellationToken);
                var payload = new GatewayResponse();

                if (loginResponse.Exception == null)
                {
                    payload.Data = loginResponse.Data;
                }
                else
                {
                    payload.Success = false;
                    payload.Messages[ErrorClientSources.ERROR_CLIENT_SOURCE_KEY] = [ErrorClientSources.AUTHENTICATION_API_SOURCE];
                    payload.Data = loginResponse.Exception.ApiError?.Error;
                }

                var e = Event.ChainCorrelation(correlationId, payload);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
