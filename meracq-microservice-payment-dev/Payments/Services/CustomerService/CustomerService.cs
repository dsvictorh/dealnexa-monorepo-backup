using Payments.Agents;
using Payments.Exceptions;
using Payments.Models;
using Payments.Schemas;
using Stripe;
using System.Net;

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

        public async Task<StripeServiceResponse<CustomerDto>> CreateCustomer(CustomerInfo data, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<CustomerDto>();

            try
            {
                var existing = await this.FindCustomer(data.CustomerId, cancellationToken);

                if (existing.Data != null)
                {
                    response.Exception = new PaymentServiceException(
                        HttpStatusCode.Conflict,
                        PaymentErrorCode.ResourceAlreadyExists,
                        "A customer already exists for this organization");
                    return response;
                }

                var customer = await this._stripeClientAgent.CustomerService.CreateAsync(
                    new CustomerCreateOptions
                    {
                        Email = data.Email,
                        Metadata = new Dictionary<string, string>
                        {
                            { "meracqCustomerId", data.CustomerId.ToString() }
                        }
                    }, cancellationToken: cancellationToken);

                response.Data = new CustomerDto
                {
                    Email = customer.Email,
                    StripeCustomerId = customer.Id
                };
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }

        public async Task<StripeServiceResponse<CustomerDto?>> GetCustomer(int customerId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<CustomerDto?>();

            var findResponse = await this.FindCustomer(customerId, cancellationToken);

            if (findResponse.Exception != null)
            {
                response.Exception = findResponse.Exception;
                return response;
            }

            if (findResponse.Data != null)
            {
                response.Data = new CustomerDto
                {
                    Email = findResponse.Data.Email,
                    StripeCustomerId = findResponse.Data.Id
                };
            }

            return response;
        }

        public async Task<StripeServiceResponse<CustomerDto>> UpdateCustomerEmail(CustomerInfo data, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<CustomerDto>();

            try
            {
                var findResponse = await this.FindCustomer(data.CustomerId, cancellationToken);

                if (findResponse.Exception != null)
                {
                    response.Exception = findResponse.Exception;
                    return response;
                }

                if (findResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(
                        HttpStatusCode.NotFound,
                        PaymentErrorCode.CustomerNotFound,
                        "Customer not found");
                    return response;
                }

                var customer = await this._stripeClientAgent.CustomerService.UpdateAsync(
                    findResponse.Data.Id,
                    new CustomerUpdateOptions
                    {
                        Email = data.Email
                    }, cancellationToken: cancellationToken);

                response.Data = new CustomerDto
                {
                    Email = customer.Email,
                    StripeCustomerId = customer.Id
                };
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }

        public async Task<StripeServiceResponse<Customer?>> FindCustomer(int customerId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<Customer?>();

            try
            {

                var searchResult = await this._stripeClientAgent.CustomerService.SearchAsync(
                    new CustomerSearchOptions
                    {
                        Query = $"metadata['meracqCustomerId']:'{customerId}'"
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
