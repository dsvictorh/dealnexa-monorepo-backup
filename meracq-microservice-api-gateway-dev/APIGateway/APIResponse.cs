using System.Net;

namespace APIGateway
{
    public class ApiResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool Success { get; set; }
        public Dictionary<string, List<string>> Messages { get; set; }
        public object? Data { get; set; }

        public ApiResponse()
        {
            this.StatusCode = HttpStatusCode.OK;
            this.Success = true;
            this.Messages = new Dictionary<string, List<string>>();
        }
    }
}