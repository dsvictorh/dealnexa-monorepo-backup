using System.Text.Json.Serialization;

namespace DealNexa.Sdk.Topic.Core
{
    public class Event<T> : Event where T : Schema
    {
        public T Schema { get; }

        internal Event(T schema) : base()
        {
            Schema = schema;
        }

        [JsonConstructor]
        internal Event(Guid correlationId, T schema) : base(correlationId)
        {
            Schema = schema;
        }
    }

    public class Event
    {
        public Guid CorrelationId { get; }

        protected Event()
        {
            this.CorrelationId = Guid.NewGuid();
        }

        [JsonConstructor]
        protected Event(Guid correlationId)
        {
            this.CorrelationId = correlationId;
        }

        public static Event StartCorrelation()
        {
            return new Event();
        }

        public static Event ChainCorrelation(Guid correlationId)
        {
            return new Event(correlationId);
        }

        public static Event<T> StartCorrelation<T>(T schema) where T : Schema
        {
            return new Event<T>(schema);
        }

        public static Event<T> ChainCorrelation<T>(Guid correlationId, T schema) where T : Schema
        {
            return new Event<T>(correlationId, schema);
        }
    }
}
