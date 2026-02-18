namespace WebApi.DataTransferObjects
{
    public class GetOrganizationTeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

    }
    public class FilterOrganizationTeamDto : ListPaginatedDto
    {
        public string? Search { get; set; }
    }

    public class InsertUpdateOrganizationTeamDto
    {
        public string Name { get; set; } = null!;
    }
}