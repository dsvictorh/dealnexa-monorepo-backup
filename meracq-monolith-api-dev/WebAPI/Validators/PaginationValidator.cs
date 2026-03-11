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
                var pageKey = nameof(dto.Page);
                _ = Check(
                        pageKey,
                        dto,
                        errors,
                        "Page has to be greater than 0",
                        (dto) => !dto.Page.HasValue || dto.Page > 0
                    );

                //Size
                var sizeKey = nameof(dto.Size);
                _ = Check(
                        sizeKey,
                        dto,
                        errors,
                        "Size has to be greater than 0",
                        (dto) => !dto.Size.HasValue || dto.Size > 0
                    );
            });
        }
    }
}
