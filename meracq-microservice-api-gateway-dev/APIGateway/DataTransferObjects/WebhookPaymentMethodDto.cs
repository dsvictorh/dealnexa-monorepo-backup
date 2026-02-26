namespace ApiGateway.DataTransferObjects
{
    public class WebhookPaymentMethodDto
    {
        public required string Json { get; set; }
        public required string Signature { get; set; }
    }
}
