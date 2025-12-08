
using Confluent.Kafka;
using DealNexa.Sdk.Topic.Client;
using DealNexa.Sdk.Topic.Core;
using TopicsCore;

namespace ConsumerApp.Handlers
{
    [Topic("test3")]
    internal class Test3Handler : TopicHandlerBase
    {
        public override async Task Handle(ConsumeResult<string, Event> result, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Key: {result.Message.Key}, {result.Message.Value.CorrelationId}");
        }
    }
}
