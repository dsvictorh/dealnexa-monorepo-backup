namespace BusinessLayer.Commands
{
    /// <summary>
    /// This base class ensures the command has the appropriate pagination fields
    /// </summary>
    public class ListPaginatedCommand
    {
        public required string? Search {  get; set; }
        public required int Page { get; set; }
        public required int Size { get; set; }
    }

    /// <summary>
    /// This base class ensures the command has the appropriate pagination fields and the authorization claims
    /// </summary>
    public class ListAuthorizedPaginatedCommand : AuthorizeCommand
    {
        public required string? Search { get; set; }
        public required int Page { get; set; }
        public required int Size { get; set; }
    }
}
