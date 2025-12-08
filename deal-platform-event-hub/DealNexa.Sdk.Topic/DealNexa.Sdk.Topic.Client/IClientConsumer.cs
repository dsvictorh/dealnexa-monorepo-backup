namespace DealNexa.Sdk.Topic.Client
{
    internal interface IClientConsumer : IDisposable
    {
        string GroupId { get; }
        void Consume(CancellationToken cancellationToken = default);
        void ThrowIfConsumeInnerTaskFailed();
    }
}
