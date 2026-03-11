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

    public static class CustomerTopics
    {
        public const string CUSTOMER_CREATE = "customer.create";
        public const string CUSTOMER_GET = "customer.get";
        public const string CUSTOMER_UPDATE = "customer.update";
    }

    public static class PaymentTopics
    {
        public const string PAYMENT_METHOD_CREATE = "payment-method.create";
        public const string PAYMENT_METHOD_LIST = "payment-method.list";
        public const string PAYMENT_METHOD_DELETE = "payment-method.delete";
        public const string PAYMENT_METHOD_DEFAULT = "payment-method.default";
        public const string PAYMENT_METHOD_REPLACE = "payment-method.replace";
        public const string PAYMENT_METHOD_EDIT = "payment-method.edit";
    }

    public static class WebhookTopics
    {
        public const string WEBHOOK_PAYMENT_METHOD = "webhook.payment-method";
    }
}
