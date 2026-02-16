using ApiGateway.DataTransferObjects;
using ApiGateway.Extensions;
using ApiGateway.Utils;

using Validations = ApiGateway.Constants.UserValidations;

namespace ApiGateway.Validators
{
    public class UserRegistrationValidator : Validator
    {
        public static bool ValidateUserRegistration(UserRegistrationDto dto, Dictionary<string, List<string>> errors)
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

                //FullName
                var (fullNameKey, fullNameLabel) = ValidationField.Set(nameof(dto.FullName));
                _ = Check(
                        fullNameKey,
                        dto,
                        errors,
                        $"{fullNameLabel} is required",
                        (dto) => !string.IsNullOrEmpty(dto.FullName)
                    ) &&
                    Check(
                        fullNameKey,
                        dto,
                        errors,
                        $"{fullNameLabel} cannot be longer than {Validations.FULL_NAME_MAX_LENGTH} characters",
                        (dto) => dto.FullName!.Length <= Validations.FULL_NAME_MAX_LENGTH
                    );

                //Password
                var (passwordKey, passwordLabel) = ValidationField.Set(nameof(dto.Password));
                _ = Check(
                        passwordKey,
                        dto,
                        errors,
                        $"{passwordLabel} is required",
                        (dto) => !string.IsNullOrEmpty(dto.Password)
                    ) &&
                    Check(
                        passwordKey,
                        dto,
                        errors,
                        $"{passwordLabel} must have between {Validations.PASSWORD_MIN_LENGTH} and {Validations.PASSWORD_MAX_LENGTH} characters",
                        (dto) => dto.Password!.Length.IsBetween(Validations.PASSWORD_MIN_LENGTH, Validations.PASSWORD_MAX_LENGTH)
                    ) &&
                    Check(
                        passwordKey,
                        dto,
                        errors,
                        $"{passwordLabel} does not meet the strength requirements",
                        (dto) => Validations.PasswordPolicy.IsMatch(dto.Password!)
                    );
            });
        }
    }
}
