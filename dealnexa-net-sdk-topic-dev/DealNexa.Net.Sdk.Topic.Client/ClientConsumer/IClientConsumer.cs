using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Core;

namespace DealNexa.Net.Sdk.Topic.Client.ClientConsumer
{
    /// <summary>
    /// Defines the contract for a Topic Client Application Client Consumer in .NET's Dependency Injection.
    /// Provides methods consuming topics, inner asynchronous task exception catching and setting the handle function for consumer.
    /// </summary>
    public interface IClientConsumerRunner
    {
        /// <summary>
        /// Group id used to group consumers for Kafka to distribute partitions per instance.
        /// </summary>
        public string GroupId { get; }

        /// <summary>
        /// Unique arbitraty identifier for the producer client intended for logging purposes.
        /// </summary>
        public string ClientId { get; }

        /// <summary>
        /// Consumes a single event from subscribed topics and executes the corresponding handler.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <exception cref="KafkaException">Thrown if all brokers are down during consumption.</exception>
        /// <exception cref="OperationCanceledException">Thrown if the operation is canceled.</exception>
        void Consume(CancellationToken cancellationToken = default);
        
        /// <summary>
        /// Concurrency bag support if you want your app get connected exceptions from asynchronous tasks
        /// Throws an exception if any inner consumer asynchronous tasks have failed.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown if one or more inner tasks are faulted.</exception>
        void ThrowIfConsumeInnerTaskFailed();
    }

    public interface IClientConsumer<T> : IClientConsumerRunner, IDisposable where T : Event
    {
        /// <summary>
        /// Registers a handler for a specific topic.
        /// </summary>
        /// <param name="topic">The topic name to handle.</param>
        /// <param name="handler">Handler function to process consumed messages.</param>
        /// <exception cref="ArgumentException">Thrown if the topic is not part of the consumer's subscription.</exception>
        void SetTopicHandler(string topic, Func<ConsumeResult<string, T>, CancellationToken, Task> handler);
    }
}
