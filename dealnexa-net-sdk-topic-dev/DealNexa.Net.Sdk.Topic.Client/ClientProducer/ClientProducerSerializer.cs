using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Client.ClientProducer
{
    /// <summary>
    /// Producer serializer that converts objects of type <typeparamref name="T"/> into JSON byte arrays.
    /// </summary>
    /// <typeparam name="T">The type of object to serialize.</typeparam>
    public class ClientProducerSerializer<T> : ISerializer<T>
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
            //TODO: create extension method to obfuscate schemas for PII and other sensitive information inside paylods for logging
            TopicClientLogger.Log(
                $"Producing topic {context.Topic}: {JsonSerializer.Serialize(data, data!.GetType(), this._options)}",
                this._logger,
                LogLevel.Debug
            );

            return JsonSerializer.SerializeToUtf8Bytes(data, data!.GetType(), _options);
        }
    }
}