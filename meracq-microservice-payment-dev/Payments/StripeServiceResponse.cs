using Payments.Constants;
using Payments.Exceptions;
using Payments.Schemas;
using System.Net;

namespace Payments
{
    public class StripeServiceResponse<T> : StripeServiceResponse
    {
        public T? Data { get; set; }

        public override async Task<GatewayResponse?> ToGatewayResponse(
            Guid correlationId,
            bool respondToGateway,
            MessageCodes? messageCodes = null,
            HttpStatusCode defaultErrorStatus = HttpStatusCode.InternalServerError)
        {
            var response = await base.ToGatewayResponse(
                correlationId,
                respondToGateway,
                messageCodes,
                defaultErrorStatus);

            if (this.Exception == null && response != null)
            {
                response.Data = this.Data;
            }

            return response;
        }
    }

    public class StripeServiceResponse
    {
        public PaymentServiceException? Exception { get; set; }

        public virtual async Task<GatewayResponse?> ToGatewayResponse(
            Guid correlationId,
            bool respondToGateway,
            MessageCodes? messageCodes = null,
            HttpStatusCode defaultErrorStatus = HttpStatusCode.InternalServerError)
        {
            var exception = this.Exception;
            if (exception == null)
            {
                return respondToGateway ? new GatewayResponse() : null;
            }

            var code = exception.Code;
            var message = exception.ErrorMessage;

            if (!respondToGateway)
            {
                throw new Exception($"Payment error ({code?.ToCodeString() ?? "unknown_code"}): {message ?? "(no message)"}");
            }

            var errorResponse = new GatewayResponse
            {
                StatusCode = defaultErrorStatus,
                Success = false,
                Data = code?.ToCodeString()
            };

            if (code != null && messageCodes != null)
            {
                var httpStatusCode = exception.HttpStatusCode;
                if (messageCodes.TryGetValue(httpStatusCode, out var codes)
                    && codes.TryGetValue(code.Value, out var error))
                {
                    errorResponse.StatusCode = httpStatusCode;
                    errorResponse.Messages.Add(error.key, error.messages
                        ?? (!string.IsNullOrWhiteSpace(message) ? [message] : []));
                }
            }

            return errorResponse;
        }
    }
}
