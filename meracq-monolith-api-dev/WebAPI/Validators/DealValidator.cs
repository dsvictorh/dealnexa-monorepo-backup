using BusinessLayer.Enums;
using WebApi.DataTransferObjects;
using Validations = WebApi.Constants.DealValidations;

namespace WebApi.Validators
{
    public class DealValidator : Validator
    {
        public static bool ValidateInsert(InsertDealDto dto, Dictionary<string, List<string>> errors)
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

                //Seller Name
                var sellerNameKey = nameof(dto.SellerName);
                _ = Check(
                        sellerNameKey,
                        dto,
                        errors,
                         $"Seller name cannot be longer than {Validations.SELLER_NAME_MAX_LENGTH} characters",
                        (dto) => (dto.SellerName?.Length ?? 0) <= Validations.SELLER_NAME_MAX_LENGTH
                    );

                //EV Range Low
                var evRangeLowKey = nameof(dto.EvRangeLow);
                _ = Check(
                        evRangeLowKey,
                        dto,
                        errors,
                        "EV low value is required",
                        (dto) => dto.EvRangeLow.HasValue
                    ) &&
                    Check(
                        evRangeLowKey,
                        dto,
                        errors,
                         "EV low value must be greater than 0",
                        (dto) => dto.EvRangeLow > 0
                    );

                //EV Range High
                var evRangeHighKey = nameof(dto.EvRangeHigh);
                _ = Check(
                        evRangeHighKey,
                        dto,
                        errors,
                        "EV high value is required",
                        (dto) => dto.EvRangeHigh.HasValue
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                         "EV high value must be greater than 0",
                        (dto) => dto.EvRangeHigh > 0
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                         $"EV high value must be greater than or equal to EV low value",
                        (dto) => dto.EvRangeHigh >= dto.EvRangeLow
                    );

                //Owner (Organization Member)
                var organizationMemberKey = nameof(dto.OrganizationMemberId);
                _ = Check(
                        organizationMemberKey,
                        dto,
                        errors,
                        "Owner is required",
                        (dto) => dto.OrganizationMemberId.HasValue
                    );

                //Portfolio Company (Organization Company)
                var organizationCompanyKey = nameof(dto.OrganizationCompanyId);
                _ = Check(
                        organizationCompanyKey,
                        dto,
                        errors,
                        "Portfolio company is required",
                        (dto) => dto.OrganizationCompanyId.HasValue
                    );

                //Deal Industry
                var dealIndustryKey = nameof(dto.DealIndustryId);
                _ = Check(
                        dealIndustryKey,
                        dto,
                        errors,
                        "Industry is required",
                        (dto) => dto.DealIndustryId.HasValue
                    ) &&
                    Check(
                        dealIndustryKey,
                        dto,
                        errors,
                        "Industry is not a valid option",
                        (dto) => Enum.IsDefined(typeof(DealIndustries), dto.DealIndustryId!)
                    );

                //Deal Priority
                var dealPriorityKey = nameof(dto.DealPriorityId);
                _ = Check(
                        dealPriorityKey,
                        dto,
                        errors,
                        "Priority is required",
                        (dto) => dto.DealPriorityId.HasValue
                    ) &&
                    Check(
                        dealPriorityKey,
                        dto,
                        errors,
                        "Priority is not a valid option",
                        (dto) => Enum.IsDefined(typeof(DealPriorities), dto.DealPriorityId!)
                    );

                //Target Close Date
                var targetCloseDateKey = nameof(dto.TargetCloseDate);
                _ = Check(
                        targetCloseDateKey,
                        dto,
                        errors,
                        "Target close date is required",
                        (dto) => dto.TargetCloseDate.HasValue
                    ) &&
                    Check(
                        targetCloseDateKey,
                        dto,
                        errors,
                         "Target close date must be a later date",
                        (dto) => dto.TargetCloseDate > DateOnly.FromDateTime(DateTime.UtcNow)
                    );
            });
        }

        public static bool ValidateUpdateInfo(UpdateDealInfoDto dto, Dictionary<string, List<string>> errors)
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

                //Seller Name
                var sellerNameKey = nameof(dto.SellerName);
                _ = Check(
                        sellerNameKey,
                        dto,
                        errors,
                         $"Seller name cannot be longer than {Validations.SELLER_NAME_MAX_LENGTH} characters",
                        (dto) => (dto.SellerName?.Length ?? 0) <= Validations.SELLER_NAME_MAX_LENGTH
                    );

                //EV Range Low
                var evRangeLowKey = nameof(dto.EvRangeLow);
                _ = Check(
                        evRangeLowKey,
                        dto,
                        errors,
                        "EV low value is required",
                        (dto) => dto.EvRangeLow.HasValue
                    ) &&
                    Check(
                        evRangeLowKey,
                        dto,
                        errors,
                        "EV low value must be greater than 0",
                        (dto) => dto.EvRangeLow > 0
                    );

                //EV Range High
                var evRangeHighKey = nameof(dto.EvRangeHigh);
                _ = Check(
                        evRangeHighKey,
                        dto,
                        errors,
                        "EV high value is required",
                        (dto) => dto.EvRangeHigh.HasValue
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                         "EV hieght value must be greater than 0",
                        (dto) => dto.EvRangeHigh > 0
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                        "EV high value must be greater than or equal to EV low value",
                        (dto) => dto.EvRangeHigh >= dto.EvRangeLow
                    );

                //Organization Member
                var organizationMemberIdKey = nameof(dto.OrganizationMemberId);
                _ = Check(
                        organizationMemberIdKey,
                        dto,
                        errors,
                        "Owner is required",
                        (dto) => dto.OrganizationMemberId.HasValue
                    );

                //Deal Industry
                var dealIndustryIdKey = nameof(dto.DealIndustryId);
                _ = Check(
                        dealIndustryIdKey,
                        dto,
                        errors,
                        "Industry is required",
                        (dto) => dto.DealIndustryId.HasValue
                    ) &&
                    Check(
                        dealIndustryIdKey,
                        dto,
                        errors,
                        "Industry is not a valid option",
                        (dto) => Enum.IsDefined(typeof(DealIndustries), dto.DealIndustryId!)
                    );

                //Deal Priority
                var dealPriorityIdKey = nameof(dto.DealPriorityId);
                _ = Check(
                        dealPriorityIdKey,
                        dto,
                        errors,
                        "Priority is required",
                        (dto) => dto.DealPriorityId.HasValue
                    ) &&
                    Check(
                        dealPriorityIdKey,
                        dto,
                        errors,
                        "Priority is not a valid option",
                        (dto) => Enum.IsDefined(typeof(DealPriorities), dto.DealPriorityId!)
                    );

                //Target Close Date
                var targetCloseDateKey = nameof(dto.TargetCloseDate);
                _ = Check(
                        targetCloseDateKey,
                        dto,
                        errors,
                        "Target close date is required",
                        (dto) => dto.TargetCloseDate.HasValue
                    ) &&
                    Check(
                        targetCloseDateKey,
                        dto,
                        errors,
                        "Target close date must be a later date",
                        (dto) => dto.TargetCloseDate > DateOnly.FromDateTime(DateTime.UtcNow)
                    );
            });
        }

        public static bool ValidateUpdateFinacials(UpdateDealFinancialsDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {

                //EV Range Low
                var evRangeLowKey = nameof(dto.EvRangeLow);
                _ = Check(
                        evRangeLowKey,
                        dto,
                        errors,
                        "EV low value is required",
                        (dto) => dto.EvRangeLow.HasValue
                    ) &&
                    Check(
                        evRangeLowKey,
                        dto,
                        errors,
                         "EV low value must be greater than 0",
                        (dto) => dto.EvRangeLow > 0
                    );

                //EV Range High
                var evRangeHighKey = nameof(dto.EvRangeHigh);
                _ = Check(
                        evRangeHighKey,
                        dto,
                        errors,
                        "EV high value is required",
                        (dto) => dto.EvRangeHigh.HasValue
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                         "EV high value must be greater than 0",
                        (dto) => dto.EvRangeHigh > 0
                    ) &&
                    Check(
                        evRangeHighKey,
                        dto,
                        errors,
                         "EV high value must be greater than or equal to EV low value",
                        (dto) => dto.EvRangeHigh >= dto.EvRangeLow
                    );

                //Potential EV Range Low 
                var potentialEvRangeLowKey = nameof(dto.PotentialEvRangeLow);
                _ = Check(
                        potentialEvRangeLowKey,
                        dto,
                        errors,
                         "Potential EV low value must be greater than 0",
                        (dto) => !dto.PotentialEvRangeLow.HasValue || dto.PotentialEvRangeLow > 0
                    ) &&
                    Check(
                        potentialEvRangeLowKey,
                        dto,
                        errors,
                        "Potential EV low value needs to be set when potential EV high value is set",
                        (dto) => !dto.PotentialEvRangeLow.HasValue || dto.PotentialEvRangeHigh.HasValue
                    );

                //Potential EV Range High
                var potentialvRangeHighKey = nameof(dto.PotentialEvRangeHigh);
                _ = Check(
                        potentialvRangeHighKey,
                        dto,
                        errors,
                         "Potential EV high value must be greater than 0",
                        (dto) => !dto.PotentialEvRangeHigh.HasValue || dto.EvRangeHigh > 0
                    ) &&
                    Check(
                        potentialEvRangeLowKey,
                        dto,
                        errors,
                        "Potential EV high value needs to be set when potential EV low value is set",
                        (dto) => !dto.PotentialEvRangeHigh.HasValue || dto.PotentialEvRangeLow.HasValue
                    ) &&
                    Check(
                        potentialvRangeHighKey,
                        dto,
                        errors,
                         "Potential EV high value must be greater than or equal to potential EV low value",
                        (dto) => dto.PotentialEvRangeHigh >= dto.PotentialEvRangeLow
                    );

                //Estimated Revenue
                var estimatedRevenueKey = nameof(dto.EstimatedRevenue);
                _ = Check(
                        estimatedRevenueKey,
                        dto,
                        errors,
                        "Estimated revenue value must be greater than 0",
                        (dto) => !dto.EstimatedRevenue.HasValue || dto.EstimatedRevenue > 0
                    );

                //Estimated EBITDA
                var estimatedEbitdaKey = nameof(dto.EstimatedEbitda);
                _ = Check(
                        estimatedEbitdaKey,
                        dto,
                        errors,
                         "Estaimted EBITDA value must be greater than 0",
                        (dto) => !dto.EstimatedEbitda.HasValue || dto.EstimatedEbitda > 0
                    );
            });
        }
    }
}
