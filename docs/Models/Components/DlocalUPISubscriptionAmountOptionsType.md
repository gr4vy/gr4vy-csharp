# DlocalUPISubscriptionAmountOptionsType

Indicates the amount type for the subscription. Allowed values are: `FIXED`, `VARIABLE`.

## Example Usage

```csharp
using Gr4vy.Models.Components;

var value = DlocalUPISubscriptionAmountOptionsType.Fixed;

// Open enum: use .Of() to create instances from custom string values
var custom = DlocalUPISubscriptionAmountOptionsType.Of("custom_value");
```


## Values

| Name       | Value      |
| ---------- | ---------- |
| `Fixed`    | FIXED      |
| `Variable` | VARIABLE   |