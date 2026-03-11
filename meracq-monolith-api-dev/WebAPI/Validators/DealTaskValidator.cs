using BusinessLayer.Enums;
using WebApi.DataTransferObjects;
using Validations = WebApi.Constants.DealTaskValidations;

namespace WebApi.Validators
{
    public class DealTaskValidator : Validator
    {
        public static bool ValidateInsertUpdate(InsertUpdateDealTaskDto dto, Dictionary<string, List<string>> errors)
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

                //Notes
                var notesKey = nameof(dto.Notes);
                _ = Check(
                        notesKey,
                        dto,
                        errors,
                         $"Notes cannot be longer than {Validations.NOTES_MAX_LENGTH} characters",
                        (dto) => (dto.Notes?.Length ?? 0) <= Validations.NOTES_MAX_LENGTH
                    );

                //Due Date
                var dueDateKey = nameof(dto.DueDate);
                _ = Check(
                        dueDateKey,
                        dto,
                        errors,
                        "Due date is required",
                        (dto) => dto.DueDate.HasValue
                    );

                //Deal Task Status
                var dealTaskStatusIdKey = nameof(dto.DealTaskStatusId);
                _ = Check(
                        dealTaskStatusIdKey,
                        dto,
                        errors,
                        "Status is required",
                        (dto) => dto.DealTaskStatusId.HasValue
                    ) &&
                    Check(
                        dealTaskStatusIdKey,
                        dto,
                        errors,
                        "Status is not a valid option",
                        (dto) => Enum.IsDefined(typeof(DealTaskStatuses), dto.DealTaskStatusId!)
                    );

                
            });
        }
    }
}
