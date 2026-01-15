using BusinessLayer.Extensions;
using BusinessLayer.Utils;
using WebAPI.DataTransferObjects;

namespace WebAPI.Validators
{
    public class UserValidator : Validator
    {
        public static bool ValidateAddNewUser(AddNewUserDTO dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                var (idKey, idLabel) = Validation.Set(nameof(dto.Id));
                _ = Check(
                        idKey, 
                        dto, 
                        errors, 
                        $"{idLabel} is required", 
                        (dto) => dto.Id != null
                    );
            });
        }
    }
}
