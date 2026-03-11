namespace BusinessLayer.Results
{
    public class WorkspaceDealResult : DealResult
    {
        public required bool IsDealOwner { get; set; }
        public required OrganizationCompanyRoleResult? OrganizationCompanyRole { get; set; }
        public required List<int> DealPemissions { get; set; }
    }
}
