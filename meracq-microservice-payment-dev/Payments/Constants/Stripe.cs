using Payments.Exceptions;
using Payments.Schemas;
using System.Net;

namespace Payments.Constants
{
    public class MessageCodes : Dictionary<HttpStatusCode, Dictionary<PaymentErrorCode, (string key, List<string>? messages)>>
    { }

    public static class PaymentMethods
    {
        public const int MAX_PER_CUSTOMER = 3;
    }

    public static class PaymentMethodCreateResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.ResourceMissing] = (
                    nameof(PaymentMethodRegistration.PaymentMethodId),
                    [
                        "The payment method provided does not exist or has already been used"
                    ]
                ),
            },
            [HttpStatusCode.Conflict] = new()
            {
                [PaymentErrorCode.ResourceAlreadyExists] = (
                    nameof(PaymentMethodRegistration.PaymentMethodId),
                    [
                        "This payment method is already attached to a customer"
                    ]
                ),
                [PaymentErrorCode.DuplicateCard] = (
                    Messages.GLOBAL_ERROR_KEY,
                    [
                        "A card with this number has already been added"
                    ]
                ),
                [PaymentErrorCode.PaymentMethodLimitReached] = (
                    Messages.GLOBAL_ERROR_KEY,
                    [
                        "You have reached the maximum of 3 payment methods. Please remove one before adding another."
                    ]
                )
            }
        };
    }

    public static class PaymentMethodDeleteResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.ResourceMissing] = (
                    nameof(PaymentMethodIdentifier.PaymentMethodId),
                    [
                        "The payment method does not exist"
                    ]
                )
            },
            [HttpStatusCode.NotFound] = new()
            {
                [PaymentErrorCode.CustomerNotFound] = (
                    Messages.GLOBAL_ERROR_KEY,
                    ["Customer not found"]
                )
            }
        };
    }

    public static class PaymentMethodSetDefaultResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.ResourceMissing] = (
                    nameof(PaymentMethodIdentifier.PaymentMethodId),
                    [
                        "The payment method does not exist"
                    ]
                )
            },
            [HttpStatusCode.NotFound] = new()
            {
                [PaymentErrorCode.CustomerNotFound] = (
                    Messages.GLOBAL_ERROR_KEY,
                    ["Customer not found"]
                )
            }
        };
    }

    public static class PaymentMethodEditResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.ResourceMissing] = (
                    nameof(PaymentMethodExpiration.PaymentMethodId),
                    [
                        "The payment method does not exist"
                    ]
                )
            },
            [HttpStatusCode.NotFound] = new()
            {
                [PaymentErrorCode.CustomerNotFound] = (
                    Messages.GLOBAL_ERROR_KEY,
                    ["Customer not found"]
                )
            }
        };
    }

    public static class CustomerCreateResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.Conflict] = new()
            {
                [PaymentErrorCode.ResourceAlreadyExists] = (
                    "email",
                    [
                        "A customer already exists for this organization"
                    ]
                )
            }
        };
    }

    public static class CustomerGetResponses
    {
        public static readonly MessageCodes MessageCodes = new() { };
    }

    public static class CustomerUpdateResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.NotFound] = new()
            {
                [PaymentErrorCode.CustomerNotFound] = (
                    Messages.GLOBAL_ERROR_KEY,
                    ["Customer not found"]
                )
            }
        };
    }

    public static class PaymentMethodReplaceResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.ResourceMissing] = (
                    nameof(PaymentMethodReplacement.PaymentMethodId),
                    [
                        "The payment method does not exist or has already been used"
                    ]
                )
            },
            [HttpStatusCode.Conflict] = new()
            {
                [PaymentErrorCode.ResourceAlreadyExists] = (
                    nameof(PaymentMethodReplacement.PaymentMethodId),
                    [
                        "This payment method is already attached to a customer"
                    ]
                ),
                [PaymentErrorCode.DuplicateCard] = (
                    Messages.GLOBAL_ERROR_KEY,
                    [
                        "A card with this number has already been added"
                    ]
                )
            },
            [HttpStatusCode.NotFound] = new()
            {
                [PaymentErrorCode.CustomerNotFound] = (
                    Messages.GLOBAL_ERROR_KEY,
                    ["Customer not found"]
                )
            }
        };
    }
}
