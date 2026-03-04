using BusinessLayer.Enums;
using WebApi.DataTransferObjects;
using WebApi.Utils;
using Validations = WebApi.Constants.DealMilestoneValidations;

namespace WebApi.Validators
{
    public class DealMilestoneValidator : Validator
    {
        public static bool ValidateInsertUpdate(InsertUpdateDealMilestoneDto dto, Dictionary<string, List<string>> errors)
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
                        (dto) => !string.IsNullOrWhiteSpace(dto.Name)
                    ) &&
                    Check(
                        nameKey,
                        dto,
                        errors,
                         $"{nameLabel} cannot be longer than {Validations.NAME_MAX_LENGTH} characters",
                        (dto) => dto.Name!.Length <= Validations.NAME_MAX_LENGTH
                    );

                //Notes
                var (notesKey, notesLabel) = ValidationField.Set(nameof(dto.Notes));
                _ = Check(
                        notesKey,
                        dto,
                        errors,
                         $"{notesKey} cannot be longer than {Validations.NOTES_MAX_LENGTH} characters",
                        (dto) => (dto.Notes?.Length ?? 0) <= Validations.NOTES_MAX_LENGTH
                    );

                //Due Date
                var (dueDateKey, dueDateLabel) = ValidationField.Set(nameof(dto.DueDate));
                _ = Check(
                        dueDateKey,
                        dto,
                        errors,
                        $"{dueDateLabel} is required",
                        (dto) => dto.DueDate.HasValue
                    );

                //Deal Milestone Status
                var (dealMilestoneStatusKey, dealMilestionStatusLabel) = ValidationField.Set(nameof(dto.DealMilestoneStatusId), ["DealMilestone", "Id"]);
                _ = Check(
                        dealMilestoneStatusKey,
                        dto,
                        errors,
                        $"{dealMilestionStatusLabel} is required",
                        (dto) => dto.DealMilestoneStatusId.HasValue
                    ) &&
                    Check(
                        dealMilestoneStatusKey,
                        dto,
                        errors,
                        $"{dealMilestionStatusLabel} is not a valid option",
                        (dto) => Enum.IsDefined(typeof(DealMilestoneStatuses), dto.DealMilestoneStatusId!)
                    );

                
            });
        }
    }
}
