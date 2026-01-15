using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Core;

namespace DealNexa.Net.Sdk.Topic.Client
{
    /// <summary>
    /// Abstract base class for handling topic events with a strongly typed schema.
    /// </summary>
    /// <typeparam name="T">Schema type associated with the event (must derive from Schema).</typeparam>
    public abstract class TopicHandlerBase<T> where T : Schema
    {
        /// <summary>
        /// Abstract method to handle a consumed message with a typed event payload.
        /// Must be implemented by derived classes.
        /// </summary>
        /// <param name="result">The consumed message containing key and <see cref="Event{T}"/> value.</param>
        /// <param name="cancellationToken">Token to observe for cancellation requests.</param>
        public abstract Task Handle(ConsumeResult<string, Event<T>> result, CancellationToken cancellationToken);
    }

    /// <summary>
    /// Abstract base class for handling topic events without a payload.
    /// </summary>
    public abstract class TopicHandlerBase
    {
        /// <summary>
        /// Abstract method to handle a consumed message without a payload.
        /// Must be implemented by derived classes.
        /// </summary>
        /// <param name="result">The consumed message containing key and <see cref="Event"/> value.</param>
        /// <param name="cancellationToken">Token to observe for cancellation requests.</param>
        public abstract Task Handle(ConsumeResult<string, Event> result, CancellationToken cancellationToken);
    }
}
