using BusinessLayer.Utils;
using WebApi.DataTransferObjects;

using Validations = WebApi.Constants.OrganizationValidations;

namespace WebApi.Validators
{
    public class OrganizationValidator : Validator
    {
        public static bool ValidateInsertOrganization(InsertOrganizationDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Name
                var (nameKey, nameLabel) = ValidationField.Set(nameof(dto.Name));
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

                //Url
                var (urlKey, urlLabel) = ValidationField.Set(nameof(dto.Url));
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
            });
        }
        public static bool ValidateUpdateOrganizationInfo(UpdateOrganizationInfoDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Name
                var (nameKey, nameLabel) = ValidationField.Set(nameof(dto.Name));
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

                //Url
                var (urlKey, urlLabel) = ValidationField.Set(nameof(dto.Url));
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
            });
        }
    }
}
