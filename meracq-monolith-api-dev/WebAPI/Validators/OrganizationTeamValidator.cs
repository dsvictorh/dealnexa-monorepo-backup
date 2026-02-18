using BusinessLayer.Utils;
using WebApi.DataTransferObjects;

namespace WebApi.Validators
{
    public class OrganizationTeamValidator : Validator
    {
        public static bool ValidateInsertUpdateOrganizationTeam(InsertUpdateOrganizationTeamDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                var (nameKey, nameLabel) = ValidationField.Set(nameof(dto.Name), "Name");
                _ = Check(
                        nameKey,
                        dto,
                        errors,
                        $"{nameLabel} is required",
                        (dto) => !string.IsNullOrWhiteSpace(dto.Name)
                    );
                _ = Check(
                        nameKey,
                        dto,
                        errors,
                        $"{nameLabel} must be 50 characters or less",
                        (dto) => dto.Name?.Length <= 50
                    );
            });
        }
    }
}
