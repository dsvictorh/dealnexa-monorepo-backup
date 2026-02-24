using WebApi.Utils;
using WebApi.DataTransferObjects;

using Validations = WebApi.Constants.CompanyValidations;

namespace WebApi.Validators
{
    public class OrganizationCompanyValidator : Validator
    {
        public static bool ValidateInsertUpdate(InsertUpdateOrganizationCompanyDto dto, Dictionary<string, List<string>> errors)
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
            });
        }
    }
}
