using WebApi.Utils;
using WebApi.DataTransferObjects;

using Validations = WebApi.Constants.OrganizationValidations;

namespace WebApi.Validators
{
    public class DealValidator : Validator
    {
        public static bool ValidateInsertUpdateInfo(InsertUpdateDealInfoDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Deal
                var (dealKey, dealLabel) = ValidationField.Set(nameof(dto.DealId), ["Id"]);
                _ = Check(
                        dealKey,
                        dto,
                        errors,
                        $"{dealLabel} is required",
                        (dto) => dto.DealId.HasValue
                    );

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

                //Seller Name
                var (sellerNameKey, sellerNameLabel) = ValidationField.Set(nameof(dto.SellerName));
                _ = Check(
                        sellerNameKey,
                        dto,
                        errors,
                         $"{sellerNameKey} cannot be longer than {Validations.NAME_MAX_LENGTH} characters",
                        (dto) => (dto.SellerName?.Length ?? 0) <= Validations.NAME_MAX_LENGTH
                    );

                //EV Range Low
                var (evRangeLowKey, evRangeLowLabel) = ValidationField.Set(nameof(dto.EvRangeLow), ["EvRange"]);
                _ = Check(
                        evRangeLowKey,
                        dto,
                        errors,
                        $"{evRangeLowLabel} is required",
                        (dto) => dto.EvRangeLow.HasValue
                    ) &&
                    Check(
                        evRangeLowKey,
                        dto,
                        errors,
                         $"{evRangeLowLabel} has to be greater than 0",
                        (dto) => dto.EvRangeLow > 0
                    );

                //EV Range High
                var (evRangeHighKey, evRangeHighLabel) = ValidationField.Set(nameof(dto.EvRangeHigh), ["EvRange"]);
                _ = Check(
                        evRangeHighKey,
                        dto,
                        errors,
                        $"{evRangeHighLabel} is required",
                        (dto) => dto.EvRangeHigh.HasValue
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                         $"{evRangeHighLabel} has to be greater than 0",
                        (dto) => dto.EvRangeHigh > 0
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                         $"{evRangeHighLabel} cannot be less than {evRangeLowLabel}",
                        (dto) => dto.EvRangeHigh > dto.EvRangeLow
                    );

                //Organization Member
                var (organizationMemberKey, _) = ValidationField.Set(nameof(dto.OrganizationMemberId));
                _ = Check(
                        organizationMemberKey,
                        dto,
                        errors,
                        "Owner is required",
                        (dto) => dto.OrganizationMemberId.HasValue
                    );

                //Organization Company
                var (organizationCompanyKey, _) = ValidationField.Set(nameof(dto.OrganizationCompanyId));
                _ = Check(
                        organizationCompanyKey,
                        dto,
                        errors,
                        "Portfolio company is required",
                        (dto) => dto.OrganizationCompanyId.HasValue
                    );

                //Deal Industry
                var (dealIndustryKey, dealIndustryLabel) = ValidationField.Set(nameof(dto.DealIndustryId), ["Deal", "Id"]);
                _ = Check(
                        dealIndustryKey,
                        dto,
                        errors,
                        $"{dealIndustryLabel} is required",
                        (dto) => dto.DealIndustryId.HasValue
                    );

                //Deal Industry
                var (dealPrioiryKey, dealPriorityLabel) = ValidationField.Set(nameof(dto.DealPriorityId), ["Deal", "Id"]);
                _ = Check(
                        dealPrioiryKey,
                        dto,
                        errors,
                        $"{dealPriorityLabel} is required",
                        (dto) => dto.DealPriorityId.HasValue
                    );

                //Target Close Date
                var (targetCloseDateKey, targetCloseDateLabel) = ValidationField.Set(nameof(dto.TargetCloseDate));
                _ = Check(
                        targetCloseDateKey,
                        dto,
                        errors,
                        $"{targetCloseDateLabel} is required",
                        (dto) => dto.TargetCloseDate.HasValue
                    ) &&
                    Check(
                        targetCloseDateKey,
                        dto,
                        errors,
                         $"{targetCloseDateLabel} cannot be a previous date",
                        (dto) => dto.TargetCloseDate > DateTime.UtcNow
                    );
            });
        }
    }
}
