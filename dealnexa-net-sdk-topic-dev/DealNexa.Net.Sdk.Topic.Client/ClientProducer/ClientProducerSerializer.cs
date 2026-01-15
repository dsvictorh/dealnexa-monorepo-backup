using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Core;
using Microsoft.Extensions.Logging;
using System.Runtime.Serialization;
using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Client.ClientProducer
{
    /// <summary>
    /// Producer serializer that converts objects of type <typeparamref name="T"/> into JSON byte arrays.
    /// </summary>
    /// <typeparam name="T">The type of object to serialize.</typeparam>
    public class ClientProducerSerializer<T> : ISerializer<T> where T : Event
    {
        private readonly ILogger? _logger;
        private readonly JsonSerializerOptions _options;

        /// <param name="options">JSON serializer options to use during serialization.</param>
        /// <param name="logger">Optional logger for diagnostic output.</param>
        public ClientProducerSerializer(JsonSerializerOptions options, ILogger? logger = null)
        {
            _logger = logger;
            _options = options;
        }

        /// <summary>
        /// Serializes the given data object into a UTF-8 encoded JSON byte array.
        /// Logs the serialized payload if a logger is provided.
        /// </summary>
        /// <param name="data">The object to serialize.</param>
        /// <param name="context">Serialization context, including topic information.</param>
        /// <returns>A byte array containing the JSON representation of the object.</returns>
        /// <exception cref="NotSupportedException">Thrown if the type <typeparamref name="T"/> is not supported by <see cref="JsonSerializer"/>.</exception>
        /// <exception cref="JsonException">Thrown if serialization fails due to invalid JSON structure.</exception>
        public byte[] Serialize(T data, SerializationContext context)
        {
            if (data == null)
            {
                throw new SerializationException("Event payload cannot be null");
            }

            var type = data.GetType();

            this._logger?.LogDebug(
                "Serializing topic '{topic}' with correlationId '{correlationId}': {event}",
                context.Topic,
                data.CorrelationId,
                JsonSerializer.Serialize(data, type, this._options)
            );

            //TODO: Validate schema and throw exception if not valid

            return JsonSerializer.SerializeToUtf8Bytes(data, type, this._options);
        }
    }
}
