namespace ApiGateway.Constants
{
    public static class TopicClient
    {
        public const string APP_KEY = "ApiGateway";

    }

    public static class GatewayTopics
    {
        public const string GATEWAY_RESPOND = "gateway.respond";
    }

    public static class UserTopics
    {
        public const string MFA_COMPLETE = "mfa.complete";
        public const string MFA_START = "mfa.start";
        public const string SESSION_LOGIN = "session.login";
        public const string SESSION_REFRESH = "session.refresh";
        public const string USER_REGISTER = "user.register";
        public const string USER_VERIFY = "user.verify";
        public const string USER_RESET_PASSWORD = "user.reset-password";
        public const string USER_UPDATE = "user.update";
        public const string USER_UPDATE_PASSWORD = "user.update-password";
    }
}
