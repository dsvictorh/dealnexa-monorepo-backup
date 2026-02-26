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
                //Email
                var (emailKey, emailLabel) = ValidationField.Set(nameof(dto.Email));
                _ = Check(
                        emailKey,
                        dto,
                        errors,
                        $"{emailLabel} is required",
                        (dto) => !string.IsNullOrEmpty(dto.Email)
                    ) &&
                    Check(
                        emailKey,
                        dto,
                        errors,
                        $"{emailLabel} cannot be longer than {Validations.EMAIL_MAX_LENGTH} characters",
                        (dto) => dto.Email!.Length <= Validations.EMAIL_MAX_LENGTH
                    ) &&
                    Check(
                        emailKey,
                        dto,
                        errors,
                        $"{emailLabel} format is not valid",
                        (dto) => Validations.EmailPolicy.IsMatch(dto.Email!)
                    );

                //PaymentMethodId
                var (paymentMethodIdKey, paymentMethodIdLabel) = ValidationField.Set(nameof(dto.PaymentMethodId));
                _ = Check(
                        paymentMethodIdKey,
                        dto,
                        errors,
                        $"{paymentMethodIdLabel} is required",
                        (dto) => !string.IsNullOrEmpty(dto.PaymentMethodId)
                    ) &&
                    Check(
                        paymentMethodIdKey,
                        dto,
                        errors,
                        $"{paymentMethodIdLabel} must start with 'pm_'",
                        (dto) => dto.PaymentMethodId!.StartsWith("pm_")
                    );
            });
        }
    }
}
