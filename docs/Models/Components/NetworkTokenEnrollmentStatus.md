# NetworkTokenEnrollmentStatus

## Example Usage

```csharp
using Gr4vy.Models.Components;

var value = NetworkTokenEnrollmentStatus.Pending;

// Open enum: use .Of() to create instances from custom string values
var custom = NetworkTokenEnrollmentStatus.Of("custom_value");
```


## Values

| Name         | Value        |
| ------------ | ------------ |
| `Pending`    | pending      |
| `Processing` | processing   |
| `Succeeded`  | succeeded    |
| `Failed`     | failed       |