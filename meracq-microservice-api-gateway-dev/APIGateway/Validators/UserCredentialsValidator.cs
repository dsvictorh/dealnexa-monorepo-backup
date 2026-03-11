using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

namespace ApiGateway.Validators
{
    public class UserCredentialsValidator : Validator
    {
        public static bool Validate(UserCredentialsDto dto, Dictionary<string, List<string>> errors)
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
                    );

                //Password
                var passwordKey = nameof(dto.Password);
                _ = Check(
                        passwordKey,
                        dto,
                        errors,
                        "Password is required",
                        (dto) => !string.IsNullOrEmpty(dto.Password)
                    );
            });
        }
    }
}
