using APIGateway.DataTransferObjects;
using APIGateway.Utils;

namespace APIGateway.Validators
{
    public class MfaInfoValidator : Validator
    {
        public static bool ValidateMfaInfo(MfaInfoDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //OOB
                var (oobKey, _) = Validation.Set(nameof(MfaInfoDto.Oob));
                _ = Check(
                        oobKey,
                        dto,
                        errors,
                        "Invalid 2Factor authentication operation. Log in again",
                        (dto) => !string.IsNullOrEmpty(dto.Oob)
                    );

                //Code
                var (codeKey, codeLabel) = Validation.Set(nameof(dto.Code));
                _ = Check(
                        codeKey,
                        dto,
                        errors,
                        $"{codeLabel} is required",
                        (dto) => !string.IsNullOrEmpty(dto.Code)
                    );
            });
        }
    }
}
