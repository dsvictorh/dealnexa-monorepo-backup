using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DealNexa.Net.Sdk.Topic.Client.ClientConsumer
{
    /// <summary>
    /// Consumer deserializer that converts objects of type  JSON byte arrays into <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of object to deserialize.</typeparam>
    public class ClientConsumerDeserializer<T> : IDeserializer<T> 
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
        /// <param name="context">Deserialization context, including topic information.</param>
        /// <returns>A new instance of <typeparamref name="T"/>.</returns>
        /// <exception cref="NotSupportedException">Thrown if the type <typeparamref name="T"/> is not supported by <see cref="JsonSerializer"/>.</exception>
        /// <exception cref="JsonException">Thrown if deserialization fails due to invalid JSON structure.</exception>
        public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            if (isNull || data.IsEmpty)
            {
                return default!;
            }

            var deserialized = JsonSerializer.Deserialize<T>(data, this._options);

            //TODO: create extension method to obfuscate schemas for PII and other sensitive information inside paylods for logging
            TopicClientLogger.Log(
                $"Receiving topic {context.Topic}: {JsonSerializer.Serialize(deserialized, deserialized!.GetType(), this._options)}",
                this._logger,
                LogLevel.Debug
            );

            return deserialized!;
        }
    }
}
