using ApiGateway.DataTransferObjects;
using ApiGateway.Extensions;
using ApiGateway.Utils;

using Validations = ApiGateway.Constants.UserValidations;

namespace ApiGateway.Validators
{
    public class UserRegistrationValidator : Validator
    {
        public static bool Validate(UserRegistrationDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Email
                var emailKey = nameof(dto.Email);
                _ = Check(
                        emailKey,
                        dto,
                        errors,
                        "Email is required",
                        (dto) => !string.IsNullOrEmpty(dto.Email)
                    ) &&
                    Check(
                        emailKey,
                        dto,
                        errors,
                        $"Email cannot be longer than {Validations.EMAIL_MAX_LENGTH} characters",
                        (dto) => dto.Email!.Length <= Validations.EMAIL_MAX_LENGTH
                    ) &&
                    Check(
                        emailKey,
                        dto,
                        errors,
                        "Email format is not valid",
                        (dto) => Validations.EmailPolicy.IsMatch(dto.Email!)
                    );

                //FullName
                var fullNameKey = nameof(dto.FullName);
                _ = Check(
                        fullNameKey,
                        dto,
                        errors,
                        "Full name is required",
                        (dto) => !string.IsNullOrEmpty(dto.FullName)
                    ) &&
                    Check(
                        fullNameKey,
                        dto,
                        errors,
                        $"Full name cannot be longer than {Validations.FULL_NAME_MAX_LENGTH} characters",
                        (dto) => dto.FullName!.Length <= Validations.FULL_NAME_MAX_LENGTH
                    );

                //Password
                var passwordKey = nameof(dto.Password);
                _ = Check(
                        passwordKey,
                        dto,
                        errors,
                        "Password is required",
                        (dto) => !string.IsNullOrEmpty(dto.Password)
                    ) &&
                    Check(
                        passwordKey,
                        dto,
                        errors,
                        $"Password must have between {Validations.PASSWORD_MIN_LENGTH} and {Validations.PASSWORD_MAX_LENGTH} characters",
                        (dto) => dto.Password!.Length.IsBetween(Validations.PASSWORD_MIN_LENGTH, Validations.PASSWORD_MAX_LENGTH)
                    ) &&
                    Check(
                        passwordKey,
                        dto,
                        errors,
                        "Password does not meet the strength requirements",
                        (dto) => Validations.PasswordPolicy.IsMatch(dto.Password!)
                    );
            });
        }
    }
}
