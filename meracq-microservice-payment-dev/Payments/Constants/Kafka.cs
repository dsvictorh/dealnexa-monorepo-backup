namespace Payments.Constants
{
    public static class ConsumerTopics
    {
        public const string CUSTOMER_CREATE = "customer.create";
        public const string CUSTOMER_GET = "customer.get";
        public const string CUSTOMER_UPDATE = "customer.update";
        public const string PAYMENT_METHOD_CREATE = "payment-method.create";
        public const string PAYMENT_METHOD_LIST = "payment-method.list";
        public const string PAYMENT_METHOD_DELETE = "payment-method.delete";
        public const string PAYMENT_METHOD_DEFAULT = "payment-method.default";
        public const string PAYMENT_METHOD_REPLACE = "payment-method.replace";
        public const string PAYMENT_METHOD_EDIT = "payment-method.edit";
        public const string WEBHOOK_PAYMENT_METHOD = "webhook.payment-method";
    }

    public static class ProducerTopics
    {
        public const string GATEWAY_RESPOND = "gateway.respond";
    }
}
