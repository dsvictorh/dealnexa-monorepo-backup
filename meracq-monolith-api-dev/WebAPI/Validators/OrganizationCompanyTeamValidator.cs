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
                var organizationTeamKey = nameof(dto.OrganizationTeamId);
                _ = Check(
                        organizationTeamKey,
                        dto,
                        errors,
                        "Team is required",
                        (dto) => dto.OrganizationTeamId.HasValue
                    );
            });
        }
    }
}
