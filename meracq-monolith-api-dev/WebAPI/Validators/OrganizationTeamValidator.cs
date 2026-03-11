using WebApi.DataTransferObjects;

using Validations = WebApi.Constants.OrganizationValidations;

namespace WebApi.Validators
{
    public class OrganizationTeamValidator : Validator
    {
        public static bool ValidateInsertUpdate(InsertUpdateOrganizationTeamDto dto, Dictionary<string, List<string>> errors)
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
                        (dto) => !string.IsNullOrWhiteSpace(dto.Name)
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
