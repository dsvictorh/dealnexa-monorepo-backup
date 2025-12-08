using Confluent.Kafka;
using System.Text;
using System.Text.Json;

namespace DealNexa.Sdk.Topic.Core
{
    public class ClientConsumerDeserializer<T> : IDeserializer<T> 
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            if (isNull || data.IsEmpty)
            {
                return default!;
            }

            return JsonSerializer.Deserialize<T>(data, _options)!;
        }
    }
}
