using WebApi.Utils;
using Meracq.Net.Sdk.Auth;
using WebApi.DataTransferObjects;

namespace WebApi.Validators
{
    public class OrganizationMemberValidator : Validator
    {
        public static bool ValidateInsert(InsertOrganizationMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {

                //App User
                var (appUserKey, appUserLabel) = ValidationField.Set(nameof(dto.AppUserId), ["Id"]);
                _ = Check(
                        appUserKey,
                        dto,
                        errors,
                        $"{appUserLabel} is required",
                        (dto) => dto.AppUserId.HasValue
                    );

                //Organization Role
                var (organizationRoleKey, organizationRoleLabel) = ValidationField.Set(nameof(dto.OrganizationRoleId), ["Id"]);
                _ = Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        $"{organizationRoleLabel} is required",
                        (dto) => dto.OrganizationRoleId.HasValue
                    ) &&
                    Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        $"{organizationRoleLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationRoles), dto.OrganizationRoleId!)
                    );
            });
        }

        public static bool ValidateUpdate(UpdateOrganizationMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Organization Role
                var (organizationRoleKey, organizationRoleLabel) = ValidationField.Set(nameof(dto.OrganizationRoleId), ["Id"]);
                _ = Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        $"{organizationRoleLabel} is required",
                        (dto) => dto.OrganizationRoleId.HasValue
                    ) &&
                    Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        $"{organizationRoleLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationRoles), dto.OrganizationRoleId!)
                    );

                //Suspended
                var (suspendedKey, suspendedLabel) = ValidationField.Set(nameof(dto.IsSuspended), ["Id"]);
                _ = Check(
                        suspendedKey,
                        dto,
                        errors,
                        $"{suspendedLabel} is required",
                        (dto) => dto.IsSuspended.HasValue
                    );
            });
        }
    }
}
