namespace ApiGateway.ResponseManager
{
    public interface IResponseManager : IDisposable
    {
        void WaitForResponse(Guid correlationId, TimeSpan timeout, CancellationToken cancellationToken);
        void ProcessResponse(Guid correlationId, GatewayResponse gatewayResponse);
        Task<GatewayResponse> GetResponse(Guid correlationId, string callerFunction);
    }
}
