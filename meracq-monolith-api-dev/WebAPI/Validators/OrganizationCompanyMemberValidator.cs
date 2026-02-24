using WebApi.Utils;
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
                var (organizationMemberKey, organizationMemberLabel) = ValidationField.Set(nameof(dto.OrganizationMemberId), ["Id"]);
                _ = Check(
                        organizationMemberKey,
                        dto,
                        errors,
                        $"{organizationMemberLabel} is required",
                        (dto) => dto.OrganizationMemberId.HasValue
                    );

                //Organization Company Role
                var (organizationCompanyRoleKey, organizationCompanyRoleLabel) = ValidationField.Set(nameof(dto.OrganizationCompanyRoleId), ["Id"]);
                _ = Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        $"{organizationCompanyRoleLabel} is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        $"{organizationCompanyRoleLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }

        public static bool ValidateUpdate(UpdateOrganizationCompanyMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Organization Company Role
                var (organizationCompanyRoleKey, organizationCompanyRoleLabel) = ValidationField.Set(nameof(dto.OrganizationCompanyRoleId), ["Id"]);
                _ = Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        $"{organizationCompanyRoleLabel} is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        organizationCompanyRoleKey,
                        dto,
                        errors,
                        $"{organizationCompanyRoleLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }
    }
}
