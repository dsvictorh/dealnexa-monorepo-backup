namespace ApiGateway.DataTransferObjects
{
    public class WebhookReceiveDto
    {
        public required string Json { get; set; }
        public required string Signature { get; set; }
    }
}
