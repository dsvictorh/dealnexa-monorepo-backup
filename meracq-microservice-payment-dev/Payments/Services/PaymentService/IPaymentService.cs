using Payments.Models;
using Payments.Schemas;

namespace Payments.Services
{
    public interface IPaymentService
    {
        Task<StripeServiceResponse<PaymentMethodDto>> AttachPaymentMethod(string stripeCustomerId, string paymentMethodId, CancellationToken cancellationToken);
        Task<StripeServiceResponse<List<PaymentMethodDto>>> ListPaymentMethods(PaymentMethodFilter data, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodDto>> DeletePaymentMethod(PaymentMethodIdentifier data, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodDto>> SetDefaultPaymentMethod(PaymentMethodIdentifier data, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodDto>> ReplacePaymentMethod(PaymentMethodReplacement data, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodDto>> EditPaymentMethod(PaymentMethodExpiration data, CancellationToken cancellationToken);
    }
}
