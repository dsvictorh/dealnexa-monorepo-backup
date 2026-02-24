using System.Net;
using Payments.Agents;
using Payments.Exceptions;
using Payments.Models;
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

        public async Task<StripeServiceResponse<PaymentMethodData>> AttachPaymentMethod(string stripeCustomerId, string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodData>();

            try
            {
                var newMethod = await this._stripeClientAgent.PaymentMethodService.GetAsync(
                    paymentMethodId, cancellationToken: cancellationToken);

                var existing = await this._stripeClientAgent.PaymentMethodService.ListAsync(
                    new PaymentMethodListOptions { Customer = stripeCustomerId },
                    cancellationToken: cancellationToken);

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

                response.Data = new PaymentMethodData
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


        public async Task<StripeServiceResponse<List<PaymentMethodData>>> ListPaymentMethods(int organizationId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<List<PaymentMethodData>>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomerByOrganization(organizationId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Data = new List<PaymentMethodData>();
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var defaultPaymentMethodId = customer.InvoiceSettings.DefaultPaymentMethodId;

                var methods = await this._stripeClientAgent.PaymentMethodService.ListAsync(
                    new PaymentMethodListOptions { Customer = customer.Id },
                    cancellationToken: cancellationToken);

                response.Data = methods.Data.Select(m => new PaymentMethodData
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

        public async Task<StripeServiceResponse<PaymentMethodData>> DeletePaymentMethod(int organizationId, string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodData>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomerByOrganization(organizationId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var defaultPaymentMethodId = customer.InvoiceSettings.DefaultPaymentMethodId;
                var wasDefault = paymentMethodId == defaultPaymentMethodId;

                var detached = await this._stripeClientAgent.PaymentMethodService.DetachAsync(
                    paymentMethodId, cancellationToken: cancellationToken);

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

                response.Data = new PaymentMethodData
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

        public async Task<StripeServiceResponse<PaymentMethodData>> SetDefaultPaymentMethod(int organizationId, string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodData>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomerByOrganization(organizationId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                await this._customerService.UpdateDefaultPaymentMethod(customer.Id, paymentMethodId, cancellationToken);

                var method = await this._stripeClientAgent.PaymentMethodService.GetAsync(
                    paymentMethodId, cancellationToken: cancellationToken);

                response.Data = new PaymentMethodData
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

        public async Task<StripeServiceResponse<PaymentMethodData>> ReplacePaymentMethod(int organizationId, string oldPaymentMethodId, string newPaymentMethodId, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodData>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomerByOrganization(organizationId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var newMethod = await this._stripeClientAgent.PaymentMethodService.GetAsync(
                    newPaymentMethodId, cancellationToken: cancellationToken);

                var fingerprint = newMethod.Card?.Fingerprint;

                if (fingerprint != null)
                {
                    var existing = await this._stripeClientAgent.PaymentMethodService.ListAsync(
                        new PaymentMethodListOptions { Customer = customer.Id },
                        cancellationToken: cancellationToken);

                    if (existing.Data.Any(m => m.Id != oldPaymentMethodId && m.Card?.Fingerprint == fingerprint))
                    {
                        response.Exception = new PaymentServiceException(
                            HttpStatusCode.Conflict, PaymentErrorCode.DuplicateCard);
                        return response;
                    }
                }

                var attached = await this._stripeClientAgent.PaymentMethodService.AttachAsync(
                    newPaymentMethodId,
                    new PaymentMethodAttachOptions { Customer = customer.Id },
                    cancellationToken: cancellationToken);

                await this._customerService.UpdateDefaultPaymentMethod(customer.Id, newPaymentMethodId, cancellationToken);

                await this._stripeClientAgent.PaymentMethodService.DetachAsync(
                    oldPaymentMethodId, cancellationToken: cancellationToken);

                response.Data = new PaymentMethodData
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

        public async Task<StripeServiceResponse<PaymentMethodData>> EditPaymentMethod(int organizationId, string paymentMethodId, long expMonth, long expYear, CancellationToken cancellationToken)
        {
            var response = new StripeServiceResponse<PaymentMethodData>();

            try
            {
                var findCustomerResponse = await this._customerService.FindCustomerByOrganization(organizationId, cancellationToken);

                if (findCustomerResponse.Data == null)
                {
                    response.Exception = new PaymentServiceException(HttpStatusCode.NotFound, PaymentErrorCode.CustomerNotFound);
                    return response;
                }

                var customer = findCustomerResponse.Data;
                var defaultPaymentMethodId = customer.InvoiceSettings?.DefaultPaymentMethodId;

                var updated = await this._stripeClientAgent.PaymentMethodService.UpdateAsync(
                    paymentMethodId,
                    new PaymentMethodUpdateOptions
                    {
                        Card = new PaymentMethodCardOptions
                        {
                            ExpMonth = expMonth,
                            ExpYear = expYear
                        }
                    }, cancellationToken: cancellationToken);

                response.Data = new PaymentMethodData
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
