namespace BusinessLayer.Results
{
    public class OrganizationTeamResult : Result
    {
        public required int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required int OrganizationId { get; set; }
    }
}