using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

using Validations = ApiGateway.Constants.UserValidations;

namespace ApiGateway.Validators
{
    public class UserUpdateValidator : Validator
    {
        public static bool Validate(UserUpdateDto dto, Dictionary<string, List<string>> errors)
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

                // FullName
                var fullNameKey = nameof(dto.FullName);
                _ = Check(
                        fullNameKey,
                        dto,
                        errors,
                        "Full name is required",
                        (dto) => !string.IsNullOrWhiteSpace(dto.FullName)
                    ) &&
                    Check(
                        fullNameKey,
                        dto,
                        errors,
                        $"Full name cannot be longer than {Validations.FULL_NAME_MAX_LENGTH} characters",
                        (dto) => dto.FullName!.Length <= Validations.FULL_NAME_MAX_LENGTH
                    );
            });
        }
    }
}
