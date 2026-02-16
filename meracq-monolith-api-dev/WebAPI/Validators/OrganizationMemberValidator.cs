using BusinessLayer.Utils;
using Meracq.Net.Sdk.Auth;
using WebApi.DataTransferObjects;

namespace WebApi.Validators
{
    public class OrganizationMemberValidator : Validator
    {
        public static bool ValidateInsertOrganizationMember(InsertOrganizationMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {

                //App User
                var (userIdKey, userIdLabel) = ValidationField.Set(nameof(dto.AppUserId), "Id");
                _ = Check(
                        userIdKey,
                        dto,
                        errors,
                        $"{userIdLabel} is required",
                        (dto) => dto.AppUserId.HasValue
                    );

                //Organization Role
                var (roleIdKey, roleIdLabel) = ValidationField.Set(nameof(dto.OrganizationRoleId), "Id");
                _ = Check(
                        roleIdKey,
                        dto,
                        errors,
                        $"{roleIdLabel} is required",
                        (dto) => dto.OrganizationRoleId.HasValue
                    ) &&
                    Check(
                        roleIdKey,
                        dto,
                        errors,
                        $"{roleIdLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationRoles), dto.OrganizationRoleId!)
                    );
            });
        }

        public static bool ValidateUpdateOrganizationMember(UpdateOrganizationMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Organization Role
                var (roleIdKey, roleIdLabel) = ValidationField.Set(nameof(dto.OrganizationRoleId), "Id");
                _ = Check(
                        roleIdKey,
                        dto,
                        errors,
                        $"{roleIdLabel} is required",
                        (dto) => dto.OrganizationRoleId.HasValue
                    ) &&
                    Check(
                        roleIdKey,
                        dto,
                        errors,
                        $"{roleIdLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationRoles), dto.OrganizationRoleId!)
                    );

                //Is Suspended
                var (suspendedKey, suspendedLabel) = ValidationField.Set(nameof(dto.IsSuspended), "Is");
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
