using System.Net;
using Payments.Agents;
using Payments.Constants;
using Payments.Exceptions;
using Payments.Models;
using Payments.Schemas;
using Stripe;

namespace Payments.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IStripeClientAgent _stripeClientAgent;
        private readonly ICustomerService _customerService;

        public PaymentService(
            IStripeClientAgent stripeClientAgent,
            ICustomerService customerService
        )
        {
            this._stripeClientAgent = stripeClientAgent;
            this._customerService = customerService;
        }

        public async Task<StripeServiceResponse<PaymentMethodDto>> AttachPaymentMethod(string stripeCustomerId, string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodDto>();

            try
            {
                var newMethod = await this._stripeClientAgent.PaymentMethodService.GetAsync(
                    paymentMethodId, cancellationToken: cancellationToken);

                var existing = await this._stripeClientAgent.PaymentMethodService.ListAsync(
                    new PaymentMethodListOptions { Customer = stripeCustomerId },
                    cancellationToken: cancellationToken);

                if (existing.Data.Count >= PaymentMethods.MAX_PER_CUSTOMER)
                {
                    response.Exception = new PaymentServiceException(
                        HttpStatusCode.Conflict, PaymentErrorCode.PaymentMethodLimitReached);
                    return response;
                }

                var fingerprint = newMethod.Card?.Fingerprint;

                if (fingerprint != null && existing.Data.Any(m => m.Card?.Fingerprint == fingerprint))
                {
                    response.Exception = new PaymentServiceException(
                        HttpStatusCode.Conflict, PaymentErrorCode.DuplicateCard);
                    return response;
                }

                var attachedMethod = await this._stripeClientAgent.PaymentMethodService.AttachAsync(
                    paymentMethodId,
                    new PaymentMethodAttachOptions { Customer = stripeCustomerId },
                    cancellationToken: cancellationToken);

                var isDefault = existing.Data.Count == 0;

                if (isDefault)
                {
                    await this._customerService.UpdateDefaultPaymentMethod(stripeCustomerId, paymentMethodId, cancellationToken);
                }

                response.Data = new PaymentMethodDto
                {
                    StripePaymentMethodId = attachedMethod.Id,
                    Type = attachedMethod.Type ?? "card",
                    Last4 = attachedMethod.Card?.Last4,
                    Brand = attachedMethod.Card?.Brand,
                    ExpMonth = attachedMethod.Card?.ExpMonth,
                    ExpYear = attachedMethod.Card?.ExpYear,
                    IsDefault = isDefault
                };
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }


        public async Task<StripeServiceResponse<List<PaymentMethodDto>>> ListPaymentMethods(PaymentMethodFilter data, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<List<PaymentMethodDto>>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomer(data.CustomerId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Data = new List<PaymentMethodDto>();
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var defaultPaymentMethodId = customer.InvoiceSettings.DefaultPaymentMethodId;

                var methods = await this._stripeClientAgent.PaymentMethodService.ListAsync(
                    new PaymentMethodListOptions { Customer = customer.Id },
                    cancellationToken: cancellationToken);

                response.Data = methods.Data.Select(m => new PaymentMethodDto
                {
                    StripePaymentMethodId = m.Id,
                    Type = m.Type ?? "card",
                    Last4 = m.Card?.Last4,
                    Brand = m.Card?.Brand,
                    ExpMonth = m.Card?.ExpMonth,
                    ExpYear = m.Card?.ExpYear,
                    IsDefault = m.Id == defaultPaymentMethodId
                }).ToList();
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }

        public async Task<StripeServiceResponse<PaymentMethodDto>> DeletePaymentMethod(PaymentMethodIdentifier data, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodDto>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomer(data.CustomerId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var defaultPaymentMethodId = customer.InvoiceSettings.DefaultPaymentMethodId;
                var wasDefault = data.PaymentMethodId == defaultPaymentMethodId;

                var detached = await this._stripeClientAgent.PaymentMethodService.DetachAsync(
                    data.PaymentMethodId, cancellationToken: cancellationToken);

                if (wasDefault)
                {
                    var remaining = await this._stripeClientAgent.PaymentMethodService.ListAsync(
                        new PaymentMethodListOptions { Customer = customer.Id },
                        cancellationToken: cancellationToken);

                    if (remaining.Data.Count > 0)
                    {
                        await this._customerService.UpdateDefaultPaymentMethod(customer.Id, remaining.Data[0].Id, cancellationToken);
                    }
                }

                response.Data = new PaymentMethodDto
                {
                    StripePaymentMethodId = detached.Id,
                    Type = detached.Type ?? "card",
                    Last4 = detached.Card?.Last4,
                    Brand = detached.Card?.Brand,
                    ExpMonth = detached.Card?.ExpMonth,
                    ExpYear = detached.Card?.ExpYear,
                    IsDefault = wasDefault
                };
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }

        public async Task<StripeServiceResponse<PaymentMethodDto>> SetDefaultPaymentMethod(PaymentMethodIdentifier data, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodDto>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomer(data.CustomerId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                await this._customerService.UpdateDefaultPaymentMethod(customer.Id, data.PaymentMethodId, cancellationToken);

                var method = await this._stripeClientAgent.PaymentMethodService.GetAsync(
                    data.PaymentMethodId, cancellationToken: cancellationToken);

                response.Data = new PaymentMethodDto
                {
                    StripePaymentMethodId = method.Id,
                    Type = method.Type ?? "card",
                    Last4 = method.Card?.Last4,
                    Brand = method.Card?.Brand,
                    ExpMonth = method.Card?.ExpMonth,
                    ExpYear = method.Card?.ExpYear,
                    IsDefault = true
                };
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }

        public async Task<StripeServiceResponse<PaymentMethodDto>> ReplacePaymentMethod(PaymentMethodReplacement data, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodDto>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomer(data.CustomerId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var newMethod = await this._stripeClientAgent.PaymentMethodService.GetAsync(
                    data.NewPaymentMethodId, cancellationToken: cancellationToken);

                var fingerprint = newMethod.Card?.Fingerprint;

                if (fingerprint != null)
                {
                    var existing = await this._stripeClientAgent.PaymentMethodService.ListAsync(
                        new PaymentMethodListOptions { Customer = customer.Id },
                        cancellationToken: cancellationToken);

                    if (existing.Data.Any(m => m.Id != data.PaymentMethodId && m.Card?.Fingerprint == fingerprint))
                    {
                        response.Exception = new PaymentServiceException(
                            HttpStatusCode.Conflict, PaymentErrorCode.DuplicateCard);
                        return response;
                    }
                }

                var attached = await this._stripeClientAgent.PaymentMethodService.AttachAsync(
                    data.NewPaymentMethodId,
                    new PaymentMethodAttachOptions { Customer = customer.Id },
                    cancellationToken: cancellationToken);

                await this._customerService.UpdateDefaultPaymentMethod(customer.Id, data.NewPaymentMethodId, cancellationToken);

                await this._stripeClientAgent.PaymentMethodService.DetachAsync(
                    data.PaymentMethodId, cancellationToken: cancellationToken);

                response.Data = new PaymentMethodDto
                {
                    StripePaymentMethodId = attached.Id,
                    Type = attached.Type ?? "card",
                    Last4 = attached.Card?.Last4,
                    Brand = attached.Card?.Brand,
                    ExpMonth = attached.Card?.ExpMonth,
                    ExpYear = attached.Card?.ExpYear,
                    IsDefault = true
                };
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }

        public async Task<StripeServiceResponse<PaymentMethodDto>> EditPaymentMethod(PaymentMethodExpiration data, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodDto>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomer(data.CustomerId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var defaultPaymentMethodId = customer.InvoiceSettings?.DefaultPaymentMethodId;

                var updated = await this._stripeClientAgent.PaymentMethodService.UpdateAsync(
                    data.PaymentMethodId,
                    new PaymentMethodUpdateOptions
                    {
                        Card = new PaymentMethodCardOptions
                        {
                            ExpMonth = data.ExpMonth,
                            ExpYear = data.ExpYear
                        }
                    }, cancellationToken: cancellationToken);

                response.Data = new PaymentMethodDto
                {
                    StripePaymentMethodId = updated.Id,
                    Type = updated.Type ?? "card",
                    Last4 = updated.Card?.Last4,
                    Brand = updated.Card?.Brand,
                    ExpMonth = updated.Card?.ExpMonth,
                    ExpYear = updated.Card?.ExpYear,
                    IsDefault = updated.Id == defaultPaymentMethodId
                };
            }
            catch (StripeException ex)
            {
                response.Exception = PaymentServiceException.FromStripe(ex);
            }

            return response;
        }
    }
}
