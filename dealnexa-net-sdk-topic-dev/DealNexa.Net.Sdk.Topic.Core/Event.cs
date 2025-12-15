using System.Text.Json.Serialization;

namespace DealNexa.Net.Sdk.Topic.Core
{
    /// <summary>
    /// Generic event class that carries a strongly typed schema.
    /// Inherits correlation behavior from the base Event class.
    /// </summary>
    /// <typeparam name="T">Schema type associated with the event (must derive from Schema).</typeparam>
    public class Event<T> : Event where T : Schema
    {
        /// <summary>
        /// The schema payload associated with this event.
        /// </summary>
        public T Payload { get; }

        internal Event(T payload) : base()
        {
            Payload = payload;
        }

        [JsonConstructor]
        internal Event(Guid correlationId, T payload) : base(correlationId)
        {
            Payload = payload;
        }
    }

    /// <summary>
    /// Base event class that manages correlation identifiers.
    /// Provides factory methods for starting and chaining correlations.
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Unique identifier used to correlate related events.
        /// </summary>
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

        /// <summary>
        /// Factory method to start a new correlation with a fresh ID.
        /// </summary>
        /// <returns>New Event with a generated correlation ID.</returns>
        public static Event StartCorrelation()
        {
            return new Event();
        }

        /// <summary>
        /// Factory method to continue an existing correlation using a given ID.
        /// </summary>
        /// <param name="correlationId">Existing correlation identifier.</param>
        /// <returns>New Event with the provided correlation ID.</returns>
        public static Event ChainCorrelation(Guid correlationId)
        {
            return new Event(correlationId);
        }

        /// <summary>
        /// Factory method to start a new correlation with a payload.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="payload">Payload for the event.</param>
        /// <returns>New Event&lt;T&gt; with a generated correlation ID.</returns>
        public static Event<T> StartCorrelation<T>(T payload) where T : Schema
        {
            return new Event<T>(payload);
        }

        /// <summary>
        /// Factory method to continue an existing correlation with a payload.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="correlationId">Existing correlation identifier.</param>
        /// <param name="payload">Payload for the event.</param>
        /// <returns>New Event&lt;T&gt; with the provided correlation ID.</returns>
        public static Event<T> ChainCorrelation<T>(Guid correlationId, T payload) where T : Schema
        {
            return new Event<T>(correlationId, payload);
        }
    }
}