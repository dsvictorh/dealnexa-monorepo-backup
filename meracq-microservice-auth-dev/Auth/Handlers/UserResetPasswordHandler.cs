using Auth.Schemas;
using Auth.Services;
using Auth.Utils;
using Auth0.AuthenticationApi;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Handlers
{
    [Topic(ConsumerTopics.USER_RESET_PASSWORD)]
    public class UserResetPasswordHandler : TopicHandlerBase<UserIdentifier>
    {
        private readonly IAuthenticationApiService authenticationApiService;
        public UserResetPasswordHandler(
            IAuthenticationApiService authenticationApiService)
        {
            this.authenticationApiService = authenticationApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserIdentifier>> result, CancellationToken cancellationToken)
        {
            var data = result.Message.Value.Payload;
            await this.authenticationApiService.SendResetPasswordEmail(data, cancellationToken);
        }
    }
}
