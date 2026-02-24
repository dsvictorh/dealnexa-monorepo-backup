namespace Payments.Constants
{
    public static class ConsumerTopics
    {
        public const string PAYMENT_METHOD_CREATE = "payment.method.create";
        public const string PAYMENT_METHOD_LIST = "payment.method.list";
        public const string PAYMENT_METHOD_DELETE = "payment.method.delete";
        public const string PAYMENT_METHOD_SET_DEFAULT = "payment.method.set-default";
        public const string PAYMENT_METHOD_REPLACE = "payment.method.replace";
        public const string PAYMENT_METHOD_EDIT = "payment.method.edit";
        public const string PAYMENT_WEBHOOK_RECEIVE = "payment.webhook.receive";
    }

    public static class ProducerTopics
    {
        public const string GATEWAY_RESPOND = "gateway.respond";
    }
}
