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
                //New Payment Method
                var newPaymentMethodIdKey = nameof(dto.NewPaymentMethodId);
                _ = Check(
                        newPaymentMethodIdKey,
                        dto,
                        errors,
                        "Payment method is required",
                        (dto) => !string.IsNullOrEmpty(dto.NewPaymentMethodId)
                    ) &&
                    Check(
                        newPaymentMethodIdKey,
                        dto,
                        errors,
                        "Payment method must start with 'pm_'",
                        (dto) => dto.NewPaymentMethodId!.StartsWith("pm_")
                    );
            });
        }
    }
}
