# DlocalUPISubscriptionOptionsFrequency

Indicates the frequency for the subscription. Allowed values are: `WEEKLY`, `MONTHLY`, `SEMI_ANNUAL`, `ANNUAL`.

## Example Usage

```csharp
using Gr4vy.Models.Components;

var value = DlocalUPISubscriptionOptionsFrequency.Weekly;

// Open enum: use .Of() to create instances from custom string values
var custom = DlocalUPISubscriptionOptionsFrequency.Of("custom_value");
```


## Values

| Name         | Value        |
| ------------ | ------------ |
| `Weekly`     | WEEKLY       |
| `Monthly`    | MONTHLY      |
| `SemiAnnual` | SEMI_ANNUAL  |
| `Annual`     | ANNUAL       |