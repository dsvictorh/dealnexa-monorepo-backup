using DealNexa.Net.Sdk.Topic.Core;

namespace DealNexa.Net.Sdk.Topic.Client
{
    /// <summary>
    /// Defines the contract for a Topic Client Application in .NET's Dependency Injection.
    /// Provides methods for posting events to topics.
    /// </summary>
    public interface ITopicClientApp
    {
        /// <summary>
        /// Posts a typed event to a topic using the appropriate producer.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="topic">Topic to which the event will be posted.</param>
        /// <param name="e">Event payload to post.</param>
        /// <param name="partitionKey">Optional partition key for message routing.</param>
        /// <exception cref="KeyNotFoundException">Thrown if no producer is registered for the schema type.</exception>
        /// <exception cref="InvalidOperationException">Thrown if posting fails due to invalid configuration or producer state.</exception>
        Task PostEventAsync<T>(string topic, Event<T> e, string? partitionKey = null) where T : Schema;

        /// <summary>
        /// Posts a "no payload" event to a topic using the appropriate producer.
        /// </summary>
        /// <param name="topic">Topic to which the event will be posted.</param>
        /// <param name="e">Event payload to post.</param>
        /// <param name="partitionKey">Optional partition key for message routing.</param>
        /// <exception cref="KeyNotFoundException">Thrown if no producer is registered for the "no payload" event.</exception>
        /// <exception cref="InvalidOperationException">Thrown if posting fails due to invalid configuration or producer state.</exception>
        Task PostEventAsync(string topic, Event e, string? partitionKey = null);
    }
}
