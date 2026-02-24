namespace BusinessLayer.Commands
{
    public class GetOrganizationCompany : AuthorizeCommand
    {
        public required int OrganizationCompanyId { get; set; }
    }

    public class InsertOrganizationCompany
    {
        public required string Name { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class UpdateOrganizationCompany : AuthorizeCommand
    {
        public required int OrganizationCompanyId { get; set; }
        public required string Name { get; set; }
    }

    public class DeleteOrganizationCompany : AuthorizeCommand
    {
        public required int OrganizationCompanyId { get; set; }
    }
}
