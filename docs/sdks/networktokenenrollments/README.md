# MerchantAccounts.NetworkTokenEnrollments

## Overview

### Available Operations

* [Get](#get) - Get network token enrollment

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