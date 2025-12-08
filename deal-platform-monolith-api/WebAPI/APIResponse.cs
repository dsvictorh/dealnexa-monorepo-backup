using System.Net;

namespace WebAPI
{
    public class APIResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool Success { get; set; }
        public List<string> Messages { get; set; } //TODO: do we want to make it a single message, a list the way it is or a list of more complex items?
        public object? Data { get; set; }

        public APIResponse()
        {
            this.StatusCode = HttpStatusCode.OK;
            this.Success = true;
            this.Messages = new List<string>();
        }
    }
}