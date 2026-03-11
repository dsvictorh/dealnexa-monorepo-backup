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
                var appUserKey = nameof(dto.AppUserId);
                _ = Check(
                        appUserKey,
                        dto,
                        errors,
                        "User is required",
                        (dto) => dto.AppUserId.HasValue
                    );

                //Organization Role
                var organizationRoleKey = nameof(dto.OrganizationRoleId);
                _ = Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        "Role is required",
                        (dto) => dto.OrganizationRoleId.HasValue
                    ) &&
                    Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        "Role is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationRoles), dto.OrganizationRoleId!)
                    );
            });
        }

        public static bool ValidateUpdate(UpdateOrganizationMemberDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Organization Role
                var organizationRoleKey = nameof(dto.OrganizationRoleId);
                _ = Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        "Role is required",
                        (dto) => dto.OrganizationRoleId.HasValue
                    ) &&
                    Check(
                        organizationRoleKey,
                        dto,
                        errors,
                        "Role is not a valid option",
                        (dto) => Enum.IsDefined(typeof(OrganizationRoles), dto.OrganizationRoleId!)
                    );

                //Suspended
                var suspendedKey = nameof(dto.IsSuspended);
                _ = Check(
                        suspendedKey,
                        dto,
                        errors,
                        "Suspended is required",
                        (dto) => dto.IsSuspended.HasValue
                    );
            });
        }
    }
}
