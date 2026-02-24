using Stripe;

namespace Payments.Services
{
  public interface ICustomerService
  {
    Task<StripeServiceResponse<Customer>> GetOrCreateCustomer(int organizationId, string email, CancellationToken cancellationToken);
    Task<StripeServiceResponse<Customer?>> FindCustomerByOrganization(int organizationId, CancellationToken cancellationToken);
    Task UpdateDefaultPaymentMethod(string customerId, string paymentMethodId, CancellationToken cancellationToken);
  }
}
