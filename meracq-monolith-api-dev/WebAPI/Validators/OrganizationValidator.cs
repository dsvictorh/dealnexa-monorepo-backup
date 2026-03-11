using WebApi.DataTransferObjects;

using Validations = WebApi.Constants.OrganizationValidations;

namespace WebApi.Validators
{
    public class OrganizationValidator : Validator
    {
        public static bool ValidateInsertUpdate(InsertUpdateOrganizationDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Name
                var nameKey = nameof(dto.Name);
                _ = Check(
                        nameKey,
                        dto,
                        errors,
                        "Name is required",
                        (dto) => !string.IsNullOrEmpty(dto.Name)
                    ) &&
                    Check(
                        nameKey,
                        dto,
                        errors,
                         $"Name cannot be longer than {Validations.NAME_MAX_LENGTH} characters",
                        (dto) => dto.Name!.Length <= Validations.NAME_MAX_LENGTH
                    );

                //Url
                var urlKey = nameof(dto.Url);
                _ = Check(
                        urlKey,
                        dto,
                        errors,
                        "Url is required",
                        (dto) => !string.IsNullOrEmpty(dto.Url)
                    ) &&
                    Check(
                        urlKey,
                        dto,
                        errors,
                         $"Url cannot be longer than {Validations.URL_MAX_LENGTH} characters",
                        (dto) => dto.Url!.Length <= Validations.URL_MAX_LENGTH
                    ) &&
                    Check(
                        urlKey,
                        dto,
                        errors,
                        "Url must contain only lowercase letters and numbers separated by hyphens",
                        (dto) => Validations.UrlPolicy.IsMatch(dto.Url!)
                    );
            });
        }
    }
}
