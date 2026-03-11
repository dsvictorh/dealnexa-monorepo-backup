using Payments.Models;
using Payments.Schemas;
using Stripe;

namespace Payments.Services
{
  public interface ICustomerService
  {
    Task<StripeServiceResponse<CustomerDto>> CreateCustomer(CustomerInfo data, CancellationToken cancellationToken);
    Task<StripeServiceResponse<CustomerDto?>> GetCustomer(int customerId, CancellationToken cancellationToken);
    Task<StripeServiceResponse<CustomerDto>> UpdateCustomerEmail(CustomerInfo data, CancellationToken cancellationToken);
    Task<StripeServiceResponse<Customer?>> FindCustomer(int customerId, CancellationToken cancellationToken);
    Task UpdateDefaultPaymentMethod(string customerId, string paymentMethodId, CancellationToken cancellationToken);
  }
}
