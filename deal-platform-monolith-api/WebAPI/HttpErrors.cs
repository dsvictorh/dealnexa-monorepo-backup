using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace WebAPI
{
    public static class HttpErrors
    {
        public static BadRequestObjectResult BadRequest(string? message = null, object? data = null)
        {
            return new BadRequestObjectResult(GetErrorAPIResponse(HttpStatusCode.BadRequest, message, data));
        }

        public static BadRequestObjectResult BadRequest(List<string> messages, object? data = null)
        {
            return new BadRequestObjectResult(GetErrorAPIResponse(HttpStatusCode.BadRequest, messages, data));
        }

        public static NotFoundObjectResult NotFound(string? message = null, object? data = null)
        {
            return new NotFoundObjectResult(GetErrorAPIResponse(HttpStatusCode.NotFound, message, data));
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

        private static APIResponse GetErrorAPIResponse(HttpStatusCode statusCode, string? message, object? data)
        {
            var messages = new List<string>();

            if (!string.IsNullOrWhiteSpace(message))
            {
                messages.Add(message);
            }

            return GetErrorAPIResponse(statusCode, messages, data);
        }

        private static APIResponse GetErrorAPIResponse(HttpStatusCode statusCode, List<string> messages, object? data)
        {
            var response = new APIResponse()
            {
                StatusCode = statusCode,
                Success = false,
                Data = data,
                Messages = messages
            };

            return response;
        }
    }
}