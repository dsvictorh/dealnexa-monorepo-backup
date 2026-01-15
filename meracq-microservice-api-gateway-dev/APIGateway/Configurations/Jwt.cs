namespace APIGateway.Configurations
{
    public class Jwt
    {
        public required string Issuer { get; init; }
        public required string Audience { get; init; }
        public required short ClockSkew { get; init; }
    }
}
