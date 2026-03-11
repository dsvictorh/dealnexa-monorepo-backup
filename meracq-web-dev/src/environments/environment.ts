export const environment = {
   api: 'https://dev.api.deal-nexa.com', //http://localhost:8081 for local development
   apiGateway: 'https://dev.api-gateway.deal-nexa.com',
   apiGatewayAuth: null as string, //http://localhost:8080 for local development in auth microservice
   apiGatewayPayments: null as string,
   stripePublishableKey: null as string,

   takingTooLongSeconds: 5
};
