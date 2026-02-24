using Payments.Models;

namespace Payments.Services
{
    public interface IPaymentService
    {
        Task<StripeServiceResponse<PaymentMethodData>> AttachPaymentMethod(string stripeCustomerId, string paymentMethodId, CancellationToken cancellationToken);
        Task<StripeServiceResponse<List<PaymentMethodData>>> ListPaymentMethods(int organizationId, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodData>> DeletePaymentMethod(int organizationId, string paymentMethodId, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodData>> SetDefaultPaymentMethod(int organizationId, string paymentMethodId, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodData>> ReplacePaymentMethod(int organizationId, string oldPaymentMethodId, string newPaymentMethodId, CancellationToken cancellationToken);
        Task<StripeServiceResponse<PaymentMethodData>> EditPaymentMethod(int organizationId, string paymentMethodId, long expMonth, long expYear, CancellationToken cancellationToken);
    }
}
