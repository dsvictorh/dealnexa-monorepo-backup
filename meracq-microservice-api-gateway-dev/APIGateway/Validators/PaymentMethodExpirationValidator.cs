using ApiGateway.DataTransferObjects;
using ApiGateway.Extensions;

namespace ApiGateway.Validators
{
    public class PaymentMethodExpirationValidator : Validator
    {
        public static bool Validate(PaymentMethodExpirationDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Exp Month
                var expMonthKey = nameof(dto.ExpMonth);
                _ = Check(
                        expMonthKey,
                        dto,
                        errors,
                        "Expiration month is required",
                        (dto) => dto.ExpMonth.HasValue
                    ) &&
                    Check(
                        expMonthKey,
                        dto,
                        errors,
                        "Expiration month must be between 1 and 12",
                        (dto) => dto.ExpMonth!.Value.IsBetween(1, 12)
                    );

                //Exp Year
                var expYearKey = nameof(dto.ExpYear);
                _ = Check(
                        expYearKey,
                        dto,
                        errors,
                        "Expiration year is required",
                        (dto) => dto.ExpYear.HasValue
                    ) &&
                    Check(
                        expYearKey,
                        dto,
                        errors,
                        "Expiration year must be current or later year",
                        (dto) => dto.ExpYear!.Value >= DateTime.UtcNow.Year
                    );
            });
        }
    }
}
