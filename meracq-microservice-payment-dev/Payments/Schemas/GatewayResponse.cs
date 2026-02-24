using DealNexa.Net.Sdk.Topic.Core;
using System.Net;

namespace Payments.Schemas
{
    public class GatewayResponse : Schema
    {
        public HttpStatusCode? StatusCode { get; set; }
        public bool Success { get; set; }
        public Dictionary<string, List<string>> Messages { get; set; }
        public object? Data { get; set; }

        public GatewayResponse()
        {
            this.Success = true;
            this.Messages = new Dictionary<string, List<string>>();
        }
    }
}
