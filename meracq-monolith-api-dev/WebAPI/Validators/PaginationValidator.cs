using WebApi.Utils;
using WebApi.DataTransferObjects;

namespace WebApi.Validators
{
    public class PaginationValidator : Validator
    {
        public static bool ValidateListPaginated(FilterPaginatedDto dto, Dictionary<string, List<string>> errors)
        {
            return Validate(dto, errors, (dto, errors) =>
            {
                //Page
                var (pageKey, pageLabel) = ValidationField.Set(nameof(dto.Page));
                _ = Check(
                        pageKey,
                        dto,
                        errors,
                        $"{pageLabel} has to be greater than 0",
                        (dto) => !dto.Page.HasValue || dto.Page > 0
                    );

                //Size
                var (sizeKey, sizeLabel) = ValidationField.Set(nameof(dto.Size));
                _ = Check(
                        sizeKey,
                        dto,
                        errors,
                        $"{sizeLabel} has to be greater than 0",
                        (dto) => !dto.Size.HasValue || dto.Size > 0
                    );
            });
        }
    }
}
