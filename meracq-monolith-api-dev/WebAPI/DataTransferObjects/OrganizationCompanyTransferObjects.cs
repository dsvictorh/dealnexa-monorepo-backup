namespace WebApi.DataTransferObjects
{
    public class FilterOrganizationCompanyDto : ListPaginatedDto
    {
        public string? Search { get; set; }
    }

    public class GetOrganizationCompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class InsertUpdateOrganizationCompanyDto
    {
        public string Name { get; set; } = null!;
    }
}
