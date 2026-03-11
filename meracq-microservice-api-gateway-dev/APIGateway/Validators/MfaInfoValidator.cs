using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

namespace ApiGateway.Validators
{
    public class MfaInfoValidator : Validator
    {
        public static bool Validate(MfaInfoDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //OOB
                var oobKey = nameof(MfaInfoDto.Oob);
                _ = Check(
                        oobKey,
                        dto,
                        errors,
                        "Invalid 2Factor authentication operation. Log in again",
                        (dto) => !string.IsNullOrEmpty(dto.Oob)
                    );

                //Code
                var codeKey = nameof(dto.Code);
                _ = Check(
                        codeKey,
                        dto,
                        errors,
                        "Code is required",
                        (dto) => !string.IsNullOrEmpty(dto.Code)
                    );
            });
        }
    }
}
