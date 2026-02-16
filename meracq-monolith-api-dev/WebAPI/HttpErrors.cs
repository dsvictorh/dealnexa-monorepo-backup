using Microsoft.AspNetCore.Mvc;
using System.Net;
using BusinessLayer.Constants;

namespace WebApi
{
    public static class HttpErrors
    {
        public static BadRequestObjectResult BadRequest(string? message = null, object? data = null)
        {
            return new BadRequestObjectResult(GetErrorAPIResponse(HttpStatusCode.BadRequest, message, data));
        }

        public static BadRequestObjectResult BadRequest(Dictionary<string, List<string>> messages, object? data = null)
        {
            return new BadRequestObjectResult(GetErrorAPIResponse(HttpStatusCode.BadRequest, messages, data));
        }

        public static NotFoundObjectResult NotFound(string? message = null, object? data = null)
        {
            return new NotFoundObjectResult(GetErrorAPIResponse(HttpStatusCode.NotFound, message, data));
        }
        public static NotFoundObjectResult NotFound(Dictionary<string, List<string>> messages, object? data = null)
        {
            return new NotFoundObjectResult(GetErrorAPIResponse(HttpStatusCode.NotFound, messages, data));
        }

        public static UnauthorizedObjectResult Unauthorized(string? message = null, object? data = null)
        {
            return new UnauthorizedObjectResult(GetErrorAPIResponse(HttpStatusCode.Unauthorized, message, data));
        }

        public static ObjectResult Forbidden(string? message = null, object? data = null)
        {
            return new ObjectResult(GetErrorAPIResponse(HttpStatusCode.Forbidden, message, data))
            {
                StatusCode = (int)HttpStatusCode.Forbidden
            };
        }

        public static ObjectResult Forbidden(Dictionary<string, List<string>> messages, object? data = null)
        {
            return new ObjectResult(GetErrorAPIResponse(HttpStatusCode.Forbidden, messages, data))
            {
                StatusCode = (int)HttpStatusCode.Forbidden
            };
        }

        private static ApiResponse GetErrorAPIResponse(HttpStatusCode statusCode, string? message, object? data)
        {
            Dictionary<string, List<string>>? messages = null;

            if (!string.IsNullOrWhiteSpace(message))
            {
                messages = new Dictionary<string, List<string>>
                {
                    [Messages.GLOBAL_ERROR_KEY] = [message]
                };
            }

            return GetErrorAPIResponse(statusCode, messages, data);
        }

        private static ApiResponse GetErrorAPIResponse(HttpStatusCode statusCode, Dictionary<string, List<string>>? messages, object? data)
        {
            var response = new ApiResponse()
            {
                StatusCode = statusCode,
                Success = false,
                Data = data,
            };

            if (messages != null)
            {
                response.Messages = messages;
            }

            return response;
        }
    }
}