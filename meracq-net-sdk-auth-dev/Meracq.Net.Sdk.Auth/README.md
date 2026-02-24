# Meracq.Net.Sdk.Auth

Utilities to implement functions for authorization validation on Meracq's token based users and organizations.

## Installation

```sh
# Meracq.Net.Sdk.Auth
dotnet add package Meracq.Net.Sdk.Auth --source https://nuget.pkg.github.com/deal-nexa/index.json
```

## Usage

To implement this functionality into your API and API Gateway projects follow these instructions:

1. In your API project allow for header `Authorization` in your CORS configuration if configuration is not `AllowAnyHeader()`.

2. Add library to DI:
    ```csharp
    //Imports
    using Meracq.Net.Sdk.Auth.Extensions;

    //Services configuration
    builder.Services.AddOrganizationAuthorization("Name=my-connection-string-name");

    ```
3. Use authorization and checks functionality:
    - Inject `IUserAuthorization` in your `controller` or `middleware` of choice to validate for user tokens using the `AuthorizeController` function which expected an `Authorization` header with a bearer token and the following controller attributes:

        - **AuthorizeOrganization**: Expects an `organizationId` route parameter with an int value and can specify a minimum organization role rank.
        - **AuthorizeOrganzationCompany**: Expects a `companyId` route parameter with an int value and can specify a minimum organization role rank and a minimum company role rank.
        - **AuthorizeDeal**: Expects a `dealId` route parameter with an int64 value and can specify a minimum organization role rank, a minimum company role rank and a specific deal permission.
        - **Authorize**: Expects user to be logged in.

    or

    - Inject `IAccecssChecks` in your class of choice to validate organizations and companies directly with the available `Access` functions.

