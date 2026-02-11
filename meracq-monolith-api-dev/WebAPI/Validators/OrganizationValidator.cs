using BusinessLayer.Utils;
using WebApi.DataTransferObjects;

using Validations = WebApi.Constants.OrganizationValidations;

namespace WebApi.Validators
{
    public class OrganizationValidator : Validator
    {
        public static bool ValidateOrganizationInfo(InsertUpdateOrganizationDTO dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                var (nameKey, nameLabel) = Validation.Set(nameof(dto.Name));
                _ = Check(
                        nameKey, 
                        dto, 
                        errors, 
                        $"{nameLabel} is required", 
                        (dto) => !string.IsNullOrEmpty(dto.Name)
                    ) &&
                    Check(
                        nameKey, 
                        dto, 
                        errors, 
                         $"{nameLabel} cannot be longer than {Validations.NAME_MAX_LENGTH} characters", 
                        (dto) => dto.Name!.Length <= Validations.NAME_MAX_LENGTH
                    );

                var (urlKey, urlLabel) = Validation.Set(nameof(dto.Url));
                _ = Check(
                        urlKey, 
                        dto, 
                        errors, 
                        $"{urlLabel} is required", 
                        (dto) => !string.IsNullOrEmpty(dto.Url)
                    ) &&
                    Check(
                        urlKey, 
                        dto, 
                        errors, 
                         $"{urlLabel} cannot be longer than {Validations.URL_MAX_LENGTH} characters", 
                        (dto) => dto.Url!.Length <= Validations.URL_MAX_LENGTH
                    ) &&
                    Check(
                        urlKey,
                        dto,
                        errors,
                        $"{urlLabel} must contain only lowercase letters and numbers separated by hyphens",
                        (dto) => Validations.UrlPolicy.IsMatch(dto.Url!)
                    );

                var (internalUsernameKey, internalUsernameLabel) = Validation.Set(nameof(dto.InternalUsername));
                _ = Check(
                        internalUsernameKey, 
                        dto, 
                        errors, 
                        $"{internalUsernameLabel} is required", 
                        (dto) => !string.IsNullOrEmpty(dto.InternalUsername)
                    ) &&
                    Check(
                        internalUsernameKey, 
                        dto, 
                        errors, 
                         $"{internalUsernameLabel} cannot be longer than {Validations.INTERNAL_USERNAME_MAX_LENGTH} characters", 
                        (dto) => dto.InternalUsername!.Length <= Validations.INTERNAL_USERNAME_MAX_LENGTH
                    ) &&
                    Check(
                        internalUsernameKey,
                        dto,
                        errors,
                        $"{internalUsernameLabel} must contain only lowercase letters and numbers separated by dots",
                        (dto) => Validations.InternalUsernamePolicy.IsMatch(dto.InternalUsername!)
                    );
            });
        }
    }
}
