using DealNexa.Net.Sdk.Topic.Core;

namespace DealNexa.Net.Sdk.Topic.Client.ClientProducer
{

    /// <summary>
    /// Defines the contract for a Topic Client Application Client Consumer in .NET's Dependency Injection.
    /// Provides methods for posting events to topics.
    /// </summary>
    public interface IClientProducer<T> : IDisposable where T : Event
    {
        /// <summary>
        /// Posts an event to the specified topic asynchronously.
        /// Validates schema compatibility before producing.
        /// </summary>
        /// <param name="topic">The topic to which the event will be posted.</param>
        /// <param name="e">The event to post.</param>
        /// <param name="partitionKey">Optional partition key for message routing.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous produce operation.</returns>
        /// <exception cref="ArgumentException">Thrown if the topic is not registered in the <see cref="TopicClientConfig.TopicRegistry"/>.</exception>
        /// <exception cref="Exception">Thrown if the topic schema does not match the producer schema type.</exception>
        /// <exception cref="TaskCanceledException">Thrown if the operation times out before completion.</exception>
        /// <exception cref="ProduceException{TKey,TValue}">Thrown if Kafka fails to deliver the message.</exception>
        Task PostEventAsync(string topic, T e, string? partitionKey = null, CancellationToken cancellationToken = default);
    }
}
