using ApiGateway.DataTransferObjects;
using ApiGateway.Extensions;
using ApiGateway.Utils;

using Validations = ApiGateway.Constants.UserValidations;

namespace ApiGateway.Validators
{
    public class UserUpdatePasswordValidator : Validator
    {
        public static bool ValidateUserPassword(UserPasswordDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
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
