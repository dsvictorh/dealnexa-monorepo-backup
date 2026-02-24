using WebApi.Utils;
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
                var (organizationMemberIdKey, organizationMemberIdLabel) = ValidationField.Set(nameof(dto.OrganizationMemberId), ["Id"]);
                _ = Check(
                        organizationMemberIdKey,
                        dto,
                        errors,
                        $"{organizationMemberIdLabel} is required",
                        (dto) => dto.OrganizationMemberId.HasValue
                    );

                var (companyRoleIdKey, companyRoleIdLabel) = ValidationField.Set(nameof(dto.OrganizationCompanyRoleId), ["Id"]);
                _ = Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        $"{companyRoleIdLabel} is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        $"{companyRoleIdLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }

        public static bool ValidateUpdateOrganizationTeamMember(UpdateOrganizationTeamMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                var (companyRoleIdKey, companyRoleIdLabel) = ValidationField.Set(nameof(dto.OrganizationCompanyRoleId), ["Id"]);
                _ = Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        $"{companyRoleIdLabel} is required",
                        (dto) => dto.OrganizationCompanyRoleId.HasValue
                    ) &&
                    Check(
                        companyRoleIdKey,
                        dto,
                        errors,
                        $"{companyRoleIdLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationCompanyRoles), dto.OrganizationCompanyRoleId!)
                    );
            });
        }
    }
}