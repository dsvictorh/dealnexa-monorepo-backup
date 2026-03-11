using WebApi.DataTransferObjects;

using Validations = WebApi.Constants.AppUserValidations;

namespace WebApi.Validators
{
    public class AppUserValidator : Validator
    {
        public static bool ValidateUpdateAppUserUsername(UpdateAppUserUsernameDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Username
                var usernameKey = nameof(dto.Username);
                _ = Check(
                        usernameKey,
                        dto,
                        errors,
                        "Username is required",
                        (dto) => !string.IsNullOrEmpty(dto.Username)
                    ) &&
                    Check(
                        usernameKey,
                        dto,
                        errors,
                        $"Username cannot be longer than {Validations.USERNAME_MAX_LENGTH} characters",
                        (dto) => dto.Username!.Length <= Validations.USERNAME_MAX_LENGTH
                    ) &&
                    Check(
                        usernameKey,
                        dto,
                        errors,
                        "Username format is not valid. Use only lowercase letters, numbers, and periods as separators",
                        (dto) => Validations.UsernamePolicy.IsMatch(dto.Username!)
                    );
            });
        }
    }
}
