using Auth.Constants;
using Auth.Models;
using Auth.Schemas;
using Auth0.Core.Exceptions;
using System.Net;

namespace Auth
{
    public class Auth0ServiceResponse<T> : Auth0ServiceResponse
    {
        public T? Data { get; set; }

        public override async Task<GatewayResponse?> ToGatewayResponse(
            Guid correlationId,
            bool respondToGateway,
            MessageCodes? messageCodes = null,
            Followups? followups = null,
            HttpStatusCode? defaultErrorStatus = null)
        {
            var response = await base.ToGatewayResponse(
                correlationId,
                respondToGateway,
                messageCodes,
                followups,
                defaultErrorStatus);

            if (this.Exception == null)
            {
                response?.Data = this.Data;
            }

            return response;
        }
    }

    public class Auth0ServiceResponse
    {
        public ErrorApiException? Exception { get; set; }

        public virtual async Task<GatewayResponse?> ToGatewayResponse(
            Guid correlationId,
            bool respondToGateway,
            MessageCodes? messageCodes = null,
            Followups? followups = null,
            HttpStatusCode? defaultErrorStatus = null)
        {
            var exception = this.Exception;
            if (exception == null)
            {
                return respondToGateway ? new GatewayResponse() : null;
            }

            var apiError = exception.ApiError;
            var code = apiError?.ErrorCode ?? apiError?.Error;
            var message = apiError?.Message;

            if (!respondToGateway)
            {
                throw new Exception($"Auth0 error ({code ?? "unknown_code"}): {message ?? exception.Message}");
            }

            Console.WriteLine($"Auth0 error ({code ?? "unknown_code"}): {message ?? exception.Message}");
            var errorResponse = new GatewayResponse
            {
                StatusCode = defaultErrorStatus,
                Success = false,
                Data = code
            };

            if (code != null)
            {
                if (messageCodes != null && messageCodes.TryGetValue(exception.StatusCode, out var codes)
                    && codes.TryGetValue(code, out var error))
                {
                    errorResponse.StatusCode = exception.StatusCode;
                    errorResponse.Messages.Add(error.key, error.messages
                        ?? (!string.IsNullOrWhiteSpace(message) ? [message] : []));
                }
                else if (followups != null && followups.Contains(code))
                {
                    errorResponse.StatusCode = HttpStatusCode.OK;
                    errorResponse.Data = new FollowupDto
                    {
                        Code = code,
                        Metadata = apiError?.ExtraData
                    };
                }
            }

            return errorResponse;
        }
    }
}
