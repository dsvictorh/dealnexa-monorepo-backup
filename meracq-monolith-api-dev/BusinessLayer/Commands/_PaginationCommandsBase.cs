namespace BusinessLayer.Commands
{
    /// <summary>
    /// This base class ensures the command has the appropriate pagination fields
    /// </summary>
    public class PaginationCommandsBase
    {
        public required int Page { get; set; }
        public required int Size { get; set; }
    }

    /// <summary>
    /// This base class ensures the command has the appropriate pagination fields
    /// </summary>
    public class AuthorizedPaginationCommandsBase : AuthorizedCommandsBase
    {
        public required int Page { get; set; }
        public required int Size { get; set; }
    }
}
