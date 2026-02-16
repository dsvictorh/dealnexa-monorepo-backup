using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

namespace ApiGateway.Validators
{
    public class UserCredentialsValidator : Validator
    {
        public static bool ValidateUserCredentials(UserCredentialsDto dto, Dictionary<string, List<string>> errors)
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
                    );

                //Password
                var (passwordKey, passwordLabel) = ValidationField.Set(nameof(dto.Password));
                _ = Check(
                        passwordKey,
                        dto,
                        errors,
                        $"{passwordLabel} is required",
                        (dto) => !string.IsNullOrEmpty(dto.Password)
                    );
            });
        }
    }
}
