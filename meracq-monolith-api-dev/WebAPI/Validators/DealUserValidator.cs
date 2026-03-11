using WebApi.DataTransferObjects;

namespace WebApi.Validators
{
    public class DealUserValidator : Validator
    {
        public static bool ValidateInsert(InsertDealUserDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //App User
                var appUserIdKey = nameof(dto.AppUserId);
                _ = Check(
                        appUserIdKey,
                        dto,
                        errors,
                        "User is required",
                        (dto) => dto.AppUserId.HasValue
                    );
            });
        }
    }
}