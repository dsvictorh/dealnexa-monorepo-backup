using Confluent.Kafka;
using DealNexa.Sdk.Topic.Core;

namespace DealNexa.Sdk.Topic.Client
{
    public abstract class TopicHandlerBase<T> where T : Schema
    {
        public abstract Task Handle(ConsumeResult<string, Event<T>> result, CancellationToken cancellationToken);
    }

    public abstract class TopicHandlerBase
    {
        public abstract Task Handle(ConsumeResult<string, Event> result, CancellationToken cancellationToken);
    }
}
