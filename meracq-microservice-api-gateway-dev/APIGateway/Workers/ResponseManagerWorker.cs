using ApiGateway.Constants;
using ApiGateway.ResponseManager;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client.ClientConsumer;
using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Workers
{
    public class ResponseManagerWorker : BackgroundService
    {
        private readonly IClientConsumer<Event<GatewayResponse>> _clientConsumer;
        private readonly IResponseManager _responseManager;
        private readonly ILogger<ResponseManagerWorker> _logger;

        public ResponseManagerWorker(
            IClientConsumer<Event<GatewayResponse>> clientConsumer,
            IResponseManager responseManager,
            ILogger<ResponseManagerWorker> logger
        )
        {
            this._clientConsumer = clientConsumer;
            this._responseManager = responseManager;
            this._logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            this._clientConsumer.SetTopicHandler(GatewayTopics.GATEWAY_RESPOND, async (result, _) =>
            {
                Console.WriteLine("WORKER_ACTION: Worker Handling...");
                var correlationId = result.Message.Value.CorrelationId;
                var payload = result.Message.Value.Payload;

                this._responseManager.ProcessResponse(correlationId, payload);
                Console.WriteLine("WORKER_ACTION: Worker Handled...");
            });

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    Console.WriteLine("WORKER_ACTION: Worker Waiting...");
                    this._clientConsumer.Consume(cancellationToken);
                    Console.WriteLine("Worker Consumed...");
                }
                catch (KafkaException kex)
                {
                    Console.WriteLine("WORKER_ACTION: WORKER FAILED");
                    this._logger.LogError(
                        kex, 
                        "Consumer '{clientId}' failed.",
                        this._clientConsumer.ClientId
                     );
                }
            }
        }
    }
}
