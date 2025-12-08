namespace DealNexa.Sdk.Topic.Client
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class TopicAttribute : Attribute
    {
        public string Topic { get; }

        public TopicAttribute(string topic)
        {
            this.Topic = topic ?? throw new ArgumentNullException(nameof(topic));
        }
    }
}
