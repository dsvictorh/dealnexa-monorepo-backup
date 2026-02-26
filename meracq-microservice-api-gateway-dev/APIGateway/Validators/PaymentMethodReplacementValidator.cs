using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

namespace ApiGateway.Validators
{
    public class PaymentMethodReplacementValidator : Validator
    {
        public static bool Validate(PaymentMethodReplacementDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //NewPaymentMethodId
                var (newPaymentMethodIdKey, newPaymentMethodIdLabel) = ValidationField.Set(nameof(dto.NewPaymentMethodId));
                _ = Check(
                        newPaymentMethodIdKey,
                        dto,
                        errors,
                        $"{newPaymentMethodIdLabel} is required",
                        (dto) => !string.IsNullOrEmpty(dto.NewPaymentMethodId)
                    ) &&
                    Check(
                        newPaymentMethodIdKey,
                        dto,
                        errors,
                        $"{newPaymentMethodIdLabel} must start with 'pm_'",
                        (dto) => dto.NewPaymentMethodId!.StartsWith("pm_")
                    );
            });
        }
    }
}
