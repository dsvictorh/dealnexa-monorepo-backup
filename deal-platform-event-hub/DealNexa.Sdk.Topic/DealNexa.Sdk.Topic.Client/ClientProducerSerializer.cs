using Confluent.Kafka;
using System.Text.Json;

namespace DealNexa.Sdk.Topic.Core
{
    public class ClientProducerSerializer<T> : ISerializer<T>
    {
        private readonly JsonSerializerOptions _options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public byte[] Serialize(T data, SerializationContext context)
        {
            Console.WriteLine($"Producing topic {context.Topic}: {JsonSerializer.Serialize(data, data!.GetType(), _options)}");
            return JsonSerializer.SerializeToUtf8Bytes(data, data!.GetType(), _options);
        }
    }
}