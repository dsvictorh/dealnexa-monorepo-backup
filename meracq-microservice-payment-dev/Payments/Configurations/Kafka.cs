namespace Payments.Configurations
{
    public class Kafka
    {
        public required string[] ConsumerTopics { get; init; }
        public required string[] ProducerTopics { get; init; }
    }
}
