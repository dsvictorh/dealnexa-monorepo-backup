using WebApi.Utils;
using WebApi.DataTransferObjects;

namespace WebApi.Validators
{
    public class OrganizationCompanyTeamValidator : Validator
    {
        public static bool ValidateInsert(InsertOrganizationCompanyTeamDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Organization Team
                var (organizationTeamKey, organizationTeamLabel) = ValidationField.Set(nameof(dto.OrganizationTeamId), ["Id"]);
                _ = Check(
                        organizationTeamKey,
                        dto,
                        errors,
                        $"{organizationTeamLabel} is required",
                        (dto) => dto.OrganizationTeamId.HasValue
                    );
            });
        }
    }
}
