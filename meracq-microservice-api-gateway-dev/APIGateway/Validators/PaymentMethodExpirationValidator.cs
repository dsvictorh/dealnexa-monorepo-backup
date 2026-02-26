using ApiGateway.DataTransferObjects;
using ApiGateway.Utils;

namespace ApiGateway.Validators
{
    public class PaymentMethodExpirationValidator : Validator
    {
        public static bool Validate(PaymentMethodExpirationDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //ExpMonth
                var (expMonthKey, expMonthLabel) = ValidationField.Set(nameof(dto.ExpMonth));
                _ = Check(
                        expMonthKey,
                        dto,
                        errors,
                        $"{expMonthLabel} is required",
                        (dto) => dto.ExpMonth.HasValue
                    ) &&
                    Check(
                        expMonthKey,
                        dto,
                        errors,
                        $"{expMonthLabel} must be between 1 and 12",
                        (dto) => dto.ExpMonth!.Value >= 1 && dto.ExpMonth!.Value <= 12
                    );

                //ExpYear
                var (expYearKey, expYearLabel) = ValidationField.Set(nameof(dto.ExpYear));
                _ = Check(
                        expYearKey,
                        dto,
                        errors,
                        $"{expYearLabel} is required",
                        (dto) => dto.ExpYear.HasValue
                    ) &&
                    Check(
                        expYearKey,
                        dto,
                        errors,
                        $"{expYearLabel} must be {DateTime.UtcNow.Year} or later",
                        (dto) => dto.ExpYear!.Value >= DateTime.UtcNow.Year
                    );
            });
        }
    }
}
