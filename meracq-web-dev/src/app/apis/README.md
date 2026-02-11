# Apis

The apis unit consists of reusable injectable services to call external web services using Angular's HttpClientService.

## Generate & Export New Api

Ensure that the newly created apis are exported accordingly on `index.ts`. To comply with the appropriate call order and http interceptor logic all calls to external services must be made through the injected `HttpService` service.

To create a new api run the following npm command:

```shell
npm run gen:api
```

### Meracq ApiGateway Endpoints (ONLY FOR MICROSERVICES)

Mercaq's API gateway project connects all endpoints from the microservices environment together in a single address, however to allow for decoupled development on local microservices without having to set all existing microservices, there is an override struture through the `environment.ts` file. For every microservice an override property should be created in the `environment.ts` file with the default value `null`:

```ts
export const environment = {
   apiGateway: 'https://dev.api.deal-nexa.com',
   apiGatewayMicroservice1: null as string,
   apiGatewayMicroservice2: null as string
   ...
```

All api files that are expected to connect through the API gateway to a specific microservice should have a `baseUrl` variable with a null check of the override variable:

```ts
private readonly _baseUrl = `${environment.apiGatewayMicroservice1 ?? environment.apiGateway}/base-route`;
```

**IMPORTANT**: This ruleset is meant to ensure seamingless granular development capabilities without having to change the code, but no deployment-based configuration (development, staging, production, etc) should use these values, these are only meant to exist in `environment.ts` for reference and `enviroment.local.ts` during local development. It also does not apply for monoliths or services that are not part of the microservices ecosystem.
