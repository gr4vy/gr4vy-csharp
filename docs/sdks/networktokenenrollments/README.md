# MerchantAccounts.NetworkTokenEnrollments

## Overview

### Available Operations

* [Create](#create) - Create network token enrollment
* [List](#list) - List network token enrollments
* [Get](#get) - Get network token enrollment

## Create

Enroll a merchant account with a card scheme for network tokens. A rejection or timeout from the provider is not an HTTP error: the enrollment is returned with a `failed` status and an `error_code`.

### Example Usage

<!-- UsageSnippet language="csharp" operationID="create_network_token_enrollment" method="post" path="/merchant-accounts/{merchant_account_id}/network-token-enrollments" -->
```csharp
using Gr4vy;
using Gr4vy.Models.Components;
using Gr4vy.Models.Requests;

var sdk = new Gr4vySDK(bearerAuth: "<YOUR_BEARER_TOKEN_HERE>");

var res = await sdk.MerchantAccounts.NetworkTokenEnrollments.CreateAsync(
    merchantAccountId: "merchant-12345",
    requestBody: CreateNetworkTokenEnrollmentBody.CreateMastercard(
        new MastercardNetworkTokenEnrollmentCreate() {
            LegalName = "Example Brand Ltd",
            DisplayName = "Example Brand",
            WebsiteUrl = "https://www.example.com",
        }
    )
);

// handle response
```

### Parameters

| Parameter                                                                                     | Type                                                                                          | Required                                                                                      | Description                                                                                   | Example                                                                                       |
| --------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- |
| `MerchantAccountId`                                                                           | *string*                                                                                      | :heavy_check_mark:                                                                            | The ID of the merchant account.                                                               | merchant-12345                                                                                |
| `RequestBody`                                                                                 | [CreateNetworkTokenEnrollmentBody](../../Models/Requests/CreateNetworkTokenEnrollmentBody.md) | :heavy_check_mark:                                                                            | N/A                                                                                           |                                                                                               |

### Response

**[NetworkTokenEnrollment](../../Models/Components/NetworkTokenEnrollment.md)**

### Errors

| Error Type                              | Status Code                             | Content Type                            |
| --------------------------------------- | --------------------------------------- | --------------------------------------- |
| Gr4vy.Models.Errors.Error400            | 400                                     | application/json                        |
| Gr4vy.Models.Errors.Error401            | 401                                     | application/json                        |
| Gr4vy.Models.Errors.Error403            | 403                                     | application/json                        |
| Gr4vy.Models.Errors.Error404            | 404                                     | application/json                        |
| Gr4vy.Models.Errors.Error405            | 405                                     | application/json                        |
| Gr4vy.Models.Errors.Error409            | 409                                     | application/json                        |
| Gr4vy.Models.Errors.HTTPValidationError | 422                                     | application/json                        |
| Gr4vy.Models.Errors.Error425            | 425                                     | application/json                        |
| Gr4vy.Models.Errors.Error429            | 429                                     | application/json                        |
| Gr4vy.Models.Errors.Error500            | 500                                     | application/json                        |
| Gr4vy.Models.Errors.Error502            | 502                                     | application/json                        |
| Gr4vy.Models.Errors.Error504            | 504                                     | application/json                        |
| Gr4vy.Models.Errors.APIException        | 4XX, 5XX                                | \*/\*                                   |

## List

List the network token enrollments of a merchant account, newest first.

### Example Usage

<!-- UsageSnippet language="csharp" operationID="list_network_token_enrollments" method="get" path="/merchant-accounts/{merchant_account_id}/network-token-enrollments" -->
```csharp
using Gr4vy;
using Gr4vy.Models.Components;
using Gr4vy.Models.Requests;

var sdk = new Gr4vySDK(bearerAuth: "<YOUR_BEARER_TOKEN_HERE>");

ListNetworkTokenEnrollmentsRequest req = new ListNetworkTokenEnrollmentsRequest() {
    MerchantAccountId = "merchant-12345",
};

ListNetworkTokenEnrollmentsResponse? res = await sdk.MerchantAccounts.NetworkTokenEnrollments.ListAsync(req);

while(res != null)
{
    // handle items

    res = await res.Next!();
}
```

### Parameters

| Parameter                                                                                         | Type                                                                                              | Required                                                                                          | Description                                                                                       |
| ------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| `request`                                                                                         | [ListNetworkTokenEnrollmentsRequest](../../Models/Requests/ListNetworkTokenEnrollmentsRequest.md) | :heavy_check_mark:                                                                                | The request object to use for the request.                                                        |

### Response

**[ListNetworkTokenEnrollmentsResponse](../../Models/Requests/ListNetworkTokenEnrollmentsResponse.md)**

### Errors

| Error Type                              | Status Code                             | Content Type                            |
| --------------------------------------- | --------------------------------------- | --------------------------------------- |
| Gr4vy.Models.Errors.Error400            | 400                                     | application/json                        |
| Gr4vy.Models.Errors.Error401            | 401                                     | application/json                        |
| Gr4vy.Models.Errors.Error403            | 403                                     | application/json                        |
| Gr4vy.Models.Errors.Error404            | 404                                     | application/json                        |
| Gr4vy.Models.Errors.Error405            | 405                                     | application/json                        |
| Gr4vy.Models.Errors.Error409            | 409                                     | application/json                        |
| Gr4vy.Models.Errors.HTTPValidationError | 422                                     | application/json                        |
| Gr4vy.Models.Errors.Error425            | 425                                     | application/json                        |
| Gr4vy.Models.Errors.Error429            | 429                                     | application/json                        |
| Gr4vy.Models.Errors.Error500            | 500                                     | application/json                        |
| Gr4vy.Models.Errors.Error502            | 502                                     | application/json                        |
| Gr4vy.Models.Errors.Error504            | 504                                     | application/json                        |
| Gr4vy.Models.Errors.APIException        | 4XX, 5XX                                | \*/\*                                   |

## Get

Get a network token enrollment of a merchant account.

### Example Usage

<!-- UsageSnippet language="csharp" operationID="get_network_token_enrollment" method="get" path="/merchant-accounts/{merchant_account_id}/network-token-enrollments/{network_token_enrollment_id}" -->
```csharp
using Gr4vy;
using Gr4vy.Models.Components;

var sdk = new Gr4vySDK(bearerAuth: "<YOUR_BEARER_TOKEN_HERE>");

var res = await sdk.MerchantAccounts.NetworkTokenEnrollments.GetAsync(
    merchantAccountId: "merchant-12345",
    networkTokenEnrollmentId: "b0a3c3f2-6a8e-4d2e-9a43-1f6f3b1c2d10"
);

// handle response
```

### Parameters

| Parameter                               | Type                                    | Required                                | Description                             | Example                                 |
| --------------------------------------- | --------------------------------------- | --------------------------------------- | --------------------------------------- | --------------------------------------- |
| `MerchantAccountId`                     | *string*                                | :heavy_check_mark:                      | The ID of the merchant account.         | merchant-12345                          |
| `NetworkTokenEnrollmentId`              | *string*                                | :heavy_check_mark:                      | The ID of the network token enrollment. | b0a3c3f2-6a8e-4d2e-9a43-1f6f3b1c2d10    |

### Response

**[NetworkTokenEnrollment](../../Models/Components/NetworkTokenEnrollment.md)**

### Errors

| Error Type                              | Status Code                             | Content Type                            |
| --------------------------------------- | --------------------------------------- | --------------------------------------- |
| Gr4vy.Models.Errors.Error400            | 400                                     | application/json                        |
| Gr4vy.Models.Errors.Error401            | 401                                     | application/json                        |
| Gr4vy.Models.Errors.Error403            | 403                                     | application/json                        |
| Gr4vy.Models.Errors.Error404            | 404                                     | application/json                        |
| Gr4vy.Models.Errors.Error405            | 405                                     | application/json                        |
| Gr4vy.Models.Errors.Error409            | 409                                     | application/json                        |
| Gr4vy.Models.Errors.HTTPValidationError | 422                                     | application/json                        |
| Gr4vy.Models.Errors.Error425            | 425                                     | application/json                        |
| Gr4vy.Models.Errors.Error429            | 429                                     | application/json                        |
| Gr4vy.Models.Errors.Error500            | 500                                     | application/json                        |
| Gr4vy.Models.Errors.Error502            | 502                                     | application/json                        |
| Gr4vy.Models.Errors.Error504            | 504                                     | application/json                        |
| Gr4vy.Models.Errors.APIException        | 4XX, 5XX                                | \*/\*                                   |