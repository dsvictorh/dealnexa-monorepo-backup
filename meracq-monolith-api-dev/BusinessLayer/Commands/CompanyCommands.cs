namespace BusinessLayer.Commands
{
    public class ListPaginatedCompanies : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class InsertCompany
    {
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class UpdateCompany
    { 
        public required int CompanyId { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class DeleteCompany
    { 
        public required int CompanyId { get; set; }
    }
}
