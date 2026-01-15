using APIGateway.Enums;

namespace APIGateway.Utils
{
    public static class Messages
    { 
        public const string GLOBAL_ERROR_KEY = "global";
    }

    public static class Authorization
    {
        public const string CLAIMS_CONTEXT_KEY = "claims";

        public static readonly Dictionary<AuthorizationEntity, string> RouteValues = new()
        {
            [AuthorizationEntity.Organization] = "organizationId"
        };
    }

    public static class RequestHeaders
    {
        public const string AUTHORIZATION = "Authorization";
        public const string REFRESH = "Refresh";
    }
}
