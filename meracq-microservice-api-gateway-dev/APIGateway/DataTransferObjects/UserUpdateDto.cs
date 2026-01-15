namespace APIGateway.DataTransferObjects
{
    public class UserUpdateDto
    {
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public UserMetadataDto UserMetadata { get; set; } = new();
    }
}
