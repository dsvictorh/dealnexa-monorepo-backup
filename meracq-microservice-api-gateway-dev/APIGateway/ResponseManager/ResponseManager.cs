using ApiGateway.Constants;
using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;

namespace ApiGateway.ResponseManager
{
    public sealed class ResponseManager : IResponseManager
    {
        private readonly ConcurrentDictionary<Guid, TaskCompletionSource<GatewayResponse>> _pendingResponses;
        private readonly ILogger<ResponseManager>? _logger;

        public ResponseManager(ILogger<ResponseManager>? logger)
        {
            this._pendingResponses = new ConcurrentDictionary<Guid, TaskCompletionSource<GatewayResponse>>();
            this._logger = logger;
        }

        public void WaitForResponse(Guid correlationId, TimeSpan timeout, CancellationToken cancellationToken)
        {
            var taskCompletionSource = new TaskCompletionSource<GatewayResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
            this._pendingResponses[correlationId] = taskCompletionSource;

            var timeoutCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCancellation.CancelAfter(timeout);
            timeoutCancellation.Token.Register(() =>
            {
                if (this._pendingResponses.TryRemove(correlationId, out var task))
                {
                    this._logger?.LogDebug(
                        "Event with correlationId '{correlationId}' timed out. Cancelling...",
                        correlationId
                    );

                    var cancelled = task.TrySetCanceled();
                    if (!cancelled)
                    {
                        this._logger?.LogWarning(
                           "POSSIBLE RESPONSE MISMANAGEMENT: Event with correlationId '{correlationId}' response was completed but a response request was not called in time.",
                           correlationId
                       );
                    }

                    this._logger?.LogDebug(
                        "Event with correlationId '{correlationId}' cancelled: {complete}.",
                        correlationId,
                        cancelled
                    );
                }
            });

            this._logger?.LogDebug(
                "Waiting for event with correlationId '{correlationId}'",
                correlationId
            );
        }

        public void ProcessResponse(Guid correlationId, GatewayResponse payload)
        {
            this._logger?.LogDebug(
                "Event with correlationId '{correlationId}' returned response. Processing...",
                correlationId
            );

            if (!this._pendingResponses.TryGetValue(correlationId, out var task))
            {
                throw new InvalidOperationException($"{nameof(ResponseManager)} invalid pending task called: Event with correlationId '{correlationId}' is not a pending action.");
            }

            var complete = task.TrySetResult(payload);
            this._logger?.LogDebug(
                "Event with correlationId '{correlationId}' completed: {complete}.",
                correlationId,
                complete
            );
        }

        public async Task<GatewayResponse> GetResponse(Guid correlationId, string callerFunction)
        {
            try
            {
                if (!this._pendingResponses.TryGetValue(correlationId, out var source))
                {
                    throw new InvalidOperationException($"{nameof(ResponseManager)} invalid pending task called: Event with correlationId '{correlationId}' is not a pending action.");
                }

                var response = await source.Task;

                this._pendingResponses.Remove(correlationId, out _);
                this._logger?.LogDebug(
                    "Event with correlationId '{correlationId}' response ready.",
                    correlationId
                );

                if (!response.Success && !response.StatusCode.HasValue)
                {
                    this._logger?.LogError(
                        "Event with correlationId '{correlationId}' failed unexpectedly on {callerFunction} function due to service response:\nData: {data}\nMessages: {messages}.",
                        correlationId,
                        callerFunction,
                        JsonSerializer.Serialize(response.Data),
                        JsonSerializer.Serialize(response.Messages)
                    );

                    response.StatusCode = HttpStatusCode.InternalServerError;
                }

                return response;
            }
            catch (OperationCanceledException)
            {
                this._logger?.LogDebug(
                    "Event with correlationId '{correlationId}' response timed out.",
                    correlationId
                );

                var response = new GatewayResponse
                {
                    Success = false,
                    StatusCode = HttpStatusCode.GatewayTimeout,
                    Messages = new Dictionary<string, List<string>>
                    {
                        [Messages.GLOBAL_ERROR_KEY] = ["Service took too long to respond"]
                    }
                };

                return response;
            }
            finally
            {
                this._logger?.LogDebug(
                    "Event with correlationId '{correlationId}' removed from queue.",
                    correlationId
                );
            }
        }

        public void Dispose()
        {
            this._pendingResponses.Clear();
        }
    }
}
