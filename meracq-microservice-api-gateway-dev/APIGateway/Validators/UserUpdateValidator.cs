using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

using Validations = ApiGateway.Constants.UserValidations;

namespace ApiGateway.Validators
{
    public class UserUpdateValidator : Validator
    {
        public static bool ValidateUserUpdate(UserUpdateDto dto, Dictionary<string, List<string>> errors)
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

                // FullName
                var (fullNameKey, fullNameLabel) = ValidationField.Set(nameof(dto.FullName));
                _ = Check(
                        fullNameKey,
                        dto,
                        errors,
                        $"{fullNameLabel} is required",
                        (dto) => !string.IsNullOrWhiteSpace(dto.FullName)
                    ) &&
                    Check(
                        fullNameKey,
                        dto,
                        errors,
                        $"{fullNameLabel} cannot be longer than {Validations.FULL_NAME_MAX_LENGTH} characters",
                        (dto) => dto.FullName!.Length <= Validations.FULL_NAME_MAX_LENGTH
                    );
            });
        }
    }
}
