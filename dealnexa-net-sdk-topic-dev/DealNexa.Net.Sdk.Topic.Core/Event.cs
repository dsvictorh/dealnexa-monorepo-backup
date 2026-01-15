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

        internal Event(Dictionary<string, object>? claims, bool isSystemElevated, bool respondToGateway, T payload) : base(claims, isSystemElevated, respondToGateway)
        {
            Payload = payload;
        }

        [JsonConstructor]
        internal Event(Guid correlationId, Dictionary<string, object>? claims, bool isSystemElevated, bool respondToGateway, T payload) : base(correlationId, claims, isSystemElevated, respondToGateway)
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

        /// <summary>
        /// Event security and access claims.
        /// </summary>
        public Dictionary<string, object> Claims { get; }

        /// <summary>
        /// Boolean flag to set if this event is a system elevated action instead of a user based action with claims.
        /// </summary>
        public bool IsSystemElevated { get; }

        /// <summary>
        /// Boolean flag to set if this event should produce a response back to an existing gateway.
        /// </summary>
        public bool RespondToGateway { get; }

        protected Event(Dictionary<string, object>? claims, bool isSystemElevated, bool respondToGateway)
            : this(Guid.NewGuid(), claims, isSystemElevated, respondToGateway)
        { }

        [JsonConstructor]
        protected Event(Guid correlationId, Dictionary<string, object>? claims, bool isSystemElevated, bool respondToGateway)
        {
            this.CorrelationId = correlationId;
            this.Claims = claims ?? [];
            this.IsSystemElevated = isSystemElevated;
            this.RespondToGateway = respondToGateway;
        }

        /// <summary>
        /// Factory method to start a new correlation without a payload.
        /// </summary>
        /// <param name="claims">Event security and access claims.</param>
        /// <param name="isSystemElevated">Whether this event is a system elevated action instead of a user based action with claims. Default: false.</param>
        /// <param name="respondToGateway">Whether this event should produce a response back to an existing gateway. Default: false.</param>
        /// <returns>New <see cref="Event"/> with a generated correlation ID.</returns>
        public static Event StartCorrelation(Dictionary<string, object>? claims = null, bool isSystemElevated = false, bool respondToGateway = false)
        {
            return new Event(claims, isSystemElevated, respondToGateway);
        }

        /// <summary>
        /// Factory method to continue an existing correlation without a payload.
        /// </summary>
        /// <param name="correlationId">Existing correlation identifier.</param>
        /// <param name="claims">Event security and access claims. Default: empty</param>
        /// <param name="isSystemElevated">Whether this event is a system elevated action instead of a user based action with claims. Default: false.</param>
        /// <param name="respondToGateway">Whether this event should produce a response back to an existing gateway. Default: false.</param>
        /// <returns>New <see cref="Event"/> with the provided correlation ID.</returns>
        public static Event ChainCorrelation(Guid correlationId, Dictionary<string, object>? claims = null, bool isSystemElevated = false, bool respondToGateway = false)
        {
            return new Event(correlationId, claims, isSystemElevated, respondToGateway);
        }

        /// <summary>
        /// Factory method to start a new correlation with a payload.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="payload">Payload for the event.</param>
        /// <param name="claims">Event security and access claims. Default: empty</param>
        /// <param name="isSystemElevated">Whether this event is a system elevated action instead of a user based action with claims. Default: false.</param>
        /// <param name="respondToGateway">Whether this event should produce a response back to an existing gateway. Default: false.</param>
        /// <returns>New <see cref="Event{T}"/> with a generated correlation ID.</returns>
        public static Event<T> StartCorrelation<T>(T payload, Dictionary<string, object>? claims = null, bool isSystemElevated = false, bool respondToGateway = false) where T : Schema
        {
            return new Event<T>(claims, isSystemElevated, respondToGateway, payload);
        }

        /// <summary>
        /// Factory method to continue an existing correlation with a new payload type.
        /// </summary>
        /// <typeparam name="T">Schema type associated with the event.</typeparam>
        /// <param name="correlationId">Existing correlation identifier.</param>
        /// <param name="payload">Payload for the event.</param>
        /// <param name="claims">Event security and access claims. Default: empty</param>
        /// <param name="isSystemElevated">Whether this event is a system elevated action instead of a user based action with claims. Default: false.</param>
        /// <param name="respondToGateway">Whether this event should produce a response back to an existing gateway. Default: false.</param>
        /// <returns>New <see cref="Event{T}"/> with the provided correlation ID.</returns>
        public static Event<T> ChainCorrelation<T>(Guid correlationId, T payload, Dictionary<string, object>? claims = null, bool isSystemElevated = false, bool respondToGateway = false) where T : Schema
        {
            return new Event<T>(correlationId, claims, isSystemElevated, respondToGateway, payload);
        }
    }
}
