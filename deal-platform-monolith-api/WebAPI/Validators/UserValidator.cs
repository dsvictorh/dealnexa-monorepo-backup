using WebAPI.DataTransferObjects;

namespace WebAPI.Validators
{
    public class UserValidator : Validator
    {
        public static bool ValidateAddNewUser(AddNewUserDTO dto, List<string> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                Check(dto, errors, "Id is required", (dto) => dto.Id.HasValue);
            });
        }
    }
}
