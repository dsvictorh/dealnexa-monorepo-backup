namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationCompanies : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class GetOrganizationCompany : AuthorizedCommandsBase
    {
        public required int OrganizationCompanyId { get; set; }
    }

    public class InsertOrganizationCompany
    {
        public required string Name { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class UpdateOrganizationCompany : AuthorizedCommandsBase
    {
        public required int OrganizationCompanyId { get; set; }
        public required string Name { get; set; }
    }

    public class DeleteOrganizationCompany : AuthorizedCommandsBase
    {
        public required int OrganizationCompanyId { get; set; }
    }
}
