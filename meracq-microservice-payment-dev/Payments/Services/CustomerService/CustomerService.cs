using Payments.Agents;
using Payments.Exceptions;
using Stripe;

namespace Payments.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IStripeClientAgent _stripeClientAgent;

        public CustomerService(
            IStripeClientAgent stripeClientAgent
        )
        {
            this._stripeClientAgent = stripeClientAgent;
        }

        public async Task<StripeServiceResponse<Customer>> GetOrCreateCustomer(int organizationId, string email, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<Customer>();

            try
            {
                var existingCustomer = await this.FindCustomerByOrganization(organizationId, cancellationToken);

                if (existingCustomer != null)
                {
                    response.Data = existingCustomer.Data;
                    return response;
                }

                response.Data = await this._stripeClientAgent.CustomerService.CreateAsync(
                   new CustomerCreateOptions
                   {
                       Email = email,
                       Metadata = new Dictionary<string, string>
                       {
                            { "organizationId", organizationId.ToString() }
                       }
                   }, cancellationToken: cancellationToken);
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }


        public async Task<StripeServiceResponse<Customer?>> FindCustomerByOrganization(int organizationId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<Customer?>();

            try
            {

                var searchResult = await this._stripeClientAgent.CustomerService.SearchAsync(
                    new CustomerSearchOptions
                    {
                        Query = $"metadata['organizationId']:'{organizationId}'"
                    }, cancellationToken: cancellationToken);

                var customer = searchResult.Data.Count > 0 ? searchResult.Data[0] : null;

                if (customer == null)
                {
                    return response;
                }

                response.Data = customer;
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }

        public async Task UpdateDefaultPaymentMethod(string customerId, string paymentMethodId, CancellationToken cancellationToken)
        {
            await this._stripeClientAgent.CustomerService.UpdateAsync(
                customerId,
                new CustomerUpdateOptions
                {
                    InvoiceSettings = new CustomerInvoiceSettingsOptions
                    {
                        DefaultPaymentMethod = paymentMethodId
                    }
                }, cancellationToken: cancellationToken);
        }
    }

}
