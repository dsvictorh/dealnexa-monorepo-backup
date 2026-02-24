namespace BusinessLayer.Results
{
    public class WorkspaceDealResult : DealResult
    {
        public required OrganizationCompanyRoleResult? OrganizationCompanyRole { get; set; }
        public required List<int> DealPemissions { get; set; }
    }
}
