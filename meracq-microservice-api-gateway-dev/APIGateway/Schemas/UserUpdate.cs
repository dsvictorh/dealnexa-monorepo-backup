using DealNexa.Net.Sdk.Topic.Core;
using System.Text.Json.Serialization;

namespace ApiGateway.Schemas
{
    public class UserUpdate : Schema
    {
        public required string UserId { get; set; }
        public required string Email { get; set; }
        public required string FullName { get; set; }
    }
}
