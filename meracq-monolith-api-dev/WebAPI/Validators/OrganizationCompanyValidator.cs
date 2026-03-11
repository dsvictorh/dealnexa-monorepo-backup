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
            });
        }
    }
}
