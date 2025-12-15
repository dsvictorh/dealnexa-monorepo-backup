namespace DealNexa.Net.Sdk.Topic.Client.Attributes
{
    /// <summary>
    /// Attribute used to mark a class as a topic handler.
    /// Associates the class with a specific topic.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class TopicAttribute : Attribute
    {
        /// <summary>
        /// Gets the name of the topic associated with the handler.
        /// </summary>
        public string Topic { get; }

        /// <param name="topic">The name of the topic.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="topic"/> is null.</exception>
        public TopicAttribute(string topic)
        {
            this.Topic = topic ?? throw new ArgumentNullException(nameof(topic));
        }
    }
}