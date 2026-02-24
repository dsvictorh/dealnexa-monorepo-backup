namespace BusinessLayer.Results
{
    public class OrganizationCompanyTeamResult
    {
        public required int Id { get; set; }
        public required OrganizationTeamResult OrganizationTeam { get; set; }
    }
}