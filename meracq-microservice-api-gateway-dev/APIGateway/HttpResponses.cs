using ApiGateway.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiGateway
{
    public static class HttpResponses
    {
        public static BadRequestObjectResult BadRequest(Dictionary<string, List<string>>? messages = null, object? data = null)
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

        public static ObjectResult Response(ApiResponse response)
        { 
            return new ObjectResult(response)
            { 
                StatusCode = (int)response.StatusCode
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
