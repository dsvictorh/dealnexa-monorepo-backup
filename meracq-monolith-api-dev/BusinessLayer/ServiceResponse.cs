using BusinessLayer.Results;
using System.Net;

namespace BusinessLayer
{
    public class ServiceResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool Success { get; set; }
        public Dictionary<string, List<string>> Messages { get; set; }

        public ServiceResponse()
        {
            this.StatusCode = HttpStatusCode.OK;
            this.Success = true;
            this.Messages = new Dictionary<string, List<string>>();
        }
    }

    public class ServiceResponse<T> : ServiceResponse where T : IResult
    {
        public T? Value;
    }
}
