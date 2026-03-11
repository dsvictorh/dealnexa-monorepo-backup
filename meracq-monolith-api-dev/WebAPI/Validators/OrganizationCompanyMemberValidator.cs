using Meracq.Net.Sdk.Auth;
using WebApi.DataTransferObjects;

namespace WebApi.Validators
{
    public class OrganizationCompanyMemberValidator : Validator
    {
        public static bool ValidateInsert(InsertOrganizationCompanyMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {

                //Organization Member
                var organizationMemberKey = nameof(dto.OrganizationMemberId);
                _ = Check(
                        organizationMemberKey,
                        dto,
                        errors,
                        "User is required",
                        (dto) => dto.OrganizationMemberId.HasValue
                    );

                //Organization Company Role
                var organizationCompanyRoleKey = nameof(dto.OrganizationCompanyRoleId);
                _ = Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        "Role is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        "Role is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }

        public static bool ValidateUpdate(UpdateOrganizationCompanyMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Portfolio Company Role (Organization Company Role)
                var organizationCompanyRoleKey = nameof(dto.OrganizationCompanyRoleId);
                _ = Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        "Portfolio company role is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        "Portfolio company role is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }
    }
}
