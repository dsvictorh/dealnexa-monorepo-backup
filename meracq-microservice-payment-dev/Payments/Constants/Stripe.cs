using Payments.Exceptions;
using System.Net;

namespace Payments.Constants
{
    public class MessageCodes : Dictionary<HttpStatusCode, Dictionary<PaymentErrorCode, (string key, List<string>? messages)>>
    { }

    public static class PaymentMethodCreateResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.ResourceMissing] = (
                    "paymentMethodId",
                    [
                        "The payment method provided does not exist or has already been used"
                    ]
                ),
                [PaymentErrorCode.InvalidRequestError] = (
                    Messages.GLOBAL_ERROR_KEY,
                    null
                )
            },
            [HttpStatusCode.Conflict] = new()
            {
                [PaymentErrorCode.ResourceAlreadyExists] = (
                    "paymentMethodId",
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
            }
        };
    }

    public static class PaymentMethodListResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.InvalidRequestError] = (
                    Messages.GLOBAL_ERROR_KEY,
                    null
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
                    "paymentMethodId",
                    [
                        "The payment method does not exist"
                    ]
                ),
                [PaymentErrorCode.InvalidRequestError] = (
                    Messages.GLOBAL_ERROR_KEY,
                    null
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
                    "paymentMethodId",
                    [
                        "The payment method does not exist"
                    ]
                ),
                [PaymentErrorCode.InvalidRequestError] = (
                    Messages.GLOBAL_ERROR_KEY,
                    null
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
                    "paymentMethodId",
                    [
                        "The payment method does not exist"
                    ]
                ),
                [PaymentErrorCode.InvalidRequestError] = (
                    Messages.GLOBAL_ERROR_KEY,
                    null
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

    public static class PaymentMethodReplaceResponses
    {
        public static readonly MessageCodes MessageCodes = new()
        {
            [HttpStatusCode.BadRequest] = new()
            {
                [PaymentErrorCode.ResourceMissing] = (
                    "paymentMethodId",
                    [
                        "The payment method does not exist or has already been used"
                    ]
                ),
                [PaymentErrorCode.InvalidRequestError] = (
                    Messages.GLOBAL_ERROR_KEY,
                    null
                )
            },
            [HttpStatusCode.Conflict] = new()
            {
                [PaymentErrorCode.ResourceAlreadyExists] = (
                    "paymentMethodId",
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
