using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.Logging;
using System.Runtime.Serialization;
using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Client.ClientConsumer
{
    /// <summary>
    /// Consumer deserializer that converts objects of type JSON byte arrays into <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of object to deserialize.</typeparam>
    public class ClientConsumerDeserializer<T> : IDeserializer<T> where T : Event
    {
        private readonly ILogger? _logger;
        private readonly JsonSerializerOptions _options;

        /// <param name="options">JSON serializer options to use during deserialization.</param>
        /// <param name="logger">Optional logger for diagnostic output.</param>
        public ClientConsumerDeserializer(JsonSerializerOptions options, ILogger? logger = null)
        {
            _logger = logger;
            _options = options;
        }

        /// <summary>
        /// Deserializes the given UTF-8 encoded JSON byte array into a <typeparamref name="T"/> object.
        /// Logs the serialized payload if a logger is provided.
        /// </summary>
        /// <param name="data">The object to deserialize.</param>
        /// <param name="isNull">Whether the value is null.</param>
        /// <param name="context">Deserialization context, including topic information.</param>
        /// <returns>A new instance of <typeparamref name="T"/>.</returns>
        /// <exception cref="NotSupportedException">Thrown if the type <typeparamref name="T"/> is not supported by <see cref="JsonSerializer"/>.</exception>
        /// <exception cref="JsonException">Thrown if deserialization fails due to invalid JSON structure.</exception>
        public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            if (isNull || data.IsEmpty)
            {
                throw new SerializationException("Event payload cannot be null");
            }

            var deserialized = JsonSerializer.Deserialize<T>(data, this._options)
                ?? throw new SerializationException("Event payload deserialized into null");

            //TODO: Validate schema and throw exception if not valid

            this._logger?.LogDebug(
                "Deserialized topic '{topic}' with correlationId '{correlationId}': {event}",
                context.Topic,
                deserialized.CorrelationId,
                JsonSerializer.Serialize(deserialized, deserialized.GetType(), this._options)
            );

            return deserialized;
        }
    }
}
