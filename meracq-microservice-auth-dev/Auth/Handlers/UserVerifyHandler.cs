using Auth.Schemas;
using Auth.Services;
using Auth.Utils;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Handlers
{
    [Topic(ConsumerTopics.USER_VERIFY)]
    public class UserVerifyHandler : TopicHandlerBase<UserIdentifier>
    {
        private readonly IManagementApiService _managementApiService;
        public UserVerifyHandler(
            IManagementApiService managementApiService)
        {
            this._managementApiService = managementApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserIdentifier>> result, CancellationToken cancellationToken)
        {
            var data = result.Message.Value.Payload;
            await this._managementApiService.SendVerifyEmail(data, cancellationToken);
        }
    }
}
