# NetworkTokenEnrollmentErrorCode

## Example Usage

```csharp
using Gr4vy.Models.Components;

var value = NetworkTokenEnrollmentErrorCode.AlreadyConfigured;

// Open enum: use .Of() to create instances from custom string values
var custom = NetworkTokenEnrollmentErrorCode.Of("custom_value");
```


## Values

| Name                | Value               |
| ------------------- | ------------------- |
| `AlreadyConfigured` | already_configured  |
| `AlreadyRegistered` | already_registered  |
| `ProviderError`     | provider_error      |
| `Rejected`          | rejected            |
| `Timeout`           | timeout             |