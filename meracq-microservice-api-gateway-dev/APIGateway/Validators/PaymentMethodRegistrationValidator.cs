using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

using Validations = ApiGateway.Constants.UserValidations;

namespace ApiGateway.Validators
{
    public class PaymentMethodRegistrationValidator : Validator
    {
        public static bool Validate(PaymentMethodRegistrationDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Payment Method
                var paymentMethodIdKey = nameof(dto.PaymentMethodId);
                _ = Check(
                        paymentMethodIdKey,
                        dto,
                        errors,
                        "Payment method is required",
                        (dto) => !string.IsNullOrEmpty(dto.PaymentMethodId)
                    ) &&
                    Check(
                        paymentMethodIdKey,
                        dto,
                        errors,
                        "Payment method must start with 'pm_'",
                        (dto) => dto.PaymentMethodId!.StartsWith("pm_")
                    );
            });
        }
    }
}
