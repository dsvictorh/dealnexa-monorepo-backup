using WebApi.DataTransferObjects;
using Meracq.Net.Sdk.Auth;

namespace WebApi.Validators
{
    public class OrganizationTeamMemberValidator : Validator
    {
        public static bool ValidateInsertOrganizationTeamMember(InsertOrganizationTeamMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                var organizationMemberIdKey = nameof(dto.OrganizationMemberId);
                _ = Check(
                        organizationMemberIdKey,
                        dto,
                        errors,
                        "User is required",
                        (dto) => dto.OrganizationMemberId.HasValue
                    );

                var companyRoleIdKey = nameof(dto.OrganizationCompanyRoleId);
                _ = Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        "Role is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        "Role is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }

        public static bool ValidateUpdateOrganizationTeamMember(UpdateOrganizationTeamMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                var companyRoleIdKey = nameof(dto.OrganizationCompanyRoleId);
                _ = Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        "Role is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        "Role is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }
    }
}