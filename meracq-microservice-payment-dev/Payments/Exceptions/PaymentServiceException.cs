using System.Net;
using Stripe;

namespace Payments.Exceptions
{
    public enum PaymentErrorCode
    {
        ResourceMissing,
        InvalidRequestError,
        ResourceAlreadyExists,
        DuplicateCard,
        CustomerNotFound,
        PaymentMethodLimitReached,
    }

    public static class PaymentErrorCodeExtensions
    {
        private static readonly Dictionary<PaymentErrorCode, string> CodeStrings = new()
        {
            [PaymentErrorCode.ResourceMissing] = "resource_missing",
            [PaymentErrorCode.InvalidRequestError] = "invalid_request_error",
            [PaymentErrorCode.ResourceAlreadyExists] = "resource_already_exists",
            [PaymentErrorCode.DuplicateCard] = "duplicate_card",
            [PaymentErrorCode.CustomerNotFound] = "customer_not_found",
            [PaymentErrorCode.PaymentMethodLimitReached] = "payment_method_limit_reached",
        };

        private static readonly Dictionary<string, PaymentErrorCode> ReverseLookup =
            CodeStrings.ToDictionary(kv => kv.Value, kv => kv.Key);

        public static string ToCodeString(this PaymentErrorCode code) => CodeStrings[code];

        public static PaymentErrorCode? FromStripeCode(string? code)
            => code != null && ReverseLookup.TryGetValue(code, out var result) ? result : null;
    }

    public class PaymentServiceException : Exception
    {
        public HttpStatusCode HttpStatusCode { get; }
        public PaymentErrorCode? Code { get; }
        public string? ErrorMessage { get; }

        public PaymentServiceException(HttpStatusCode httpStatusCode, PaymentErrorCode? code = null, string? message = null)
            : base(code != null ? $"{code.Value.ToCodeString()}: {message ?? "(no message)"}" : message ?? "(no code or message)")
        {
            this.HttpStatusCode = httpStatusCode;
            this.Code = code;
            this.ErrorMessage = message;
        }

        public static PaymentServiceException FromStripe(StripeException ex)
        {
            return new PaymentServiceException(
                (HttpStatusCode)ex.HttpStatusCode,
                PaymentErrorCodeExtensions.FromStripeCode(ex.StripeError?.Code),
                ex.StripeError?.Message ?? ex.Message);
        }
    }
}
