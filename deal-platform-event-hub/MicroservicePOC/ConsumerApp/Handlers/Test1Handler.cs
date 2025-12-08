
using Confluent.Kafka;
using DealNexa.Sdk.Topic.Client;
using DealNexa.Sdk.Topic.Core;
using TopicsCore;

namespace ConsumerApp.Handlers
{
    [Topic("test1")]
    internal class Test1Handler : TopicHandlerBase<Test>
    {
        public override async Task Handle(ConsumeResult<string, Event<Test>> result, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Key: {result.Message.Key}, {result.Message.Value.CorrelationId} - {result.Message.Value.Schema.Prop1}");
        }
    }
}
