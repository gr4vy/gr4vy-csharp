# NetworkTokenEnrollmentBusinessIdentificationType

Visa's business identification types, without the personal IDs (`SSN`,
`SIN`) and `BID`, which requires contacting Visa first.

## Example Usage

```csharp
using Gr4vy.Models.Components;

var value = NetworkTokenEnrollmentBusinessIdentificationType.Abn;

// Open enum: use .Of() to create instances from custom string values
var custom = NetworkTokenEnrollmentBusinessIdentificationType.Of("custom_value");
```


## Values

| Name              | Value             |
| ----------------- | ----------------- |
| `Abn`             | ABN               |
| `Acn`             | ACN               |
| `Bin`             | BIN               |
| `Bir`             | BIR               |
| `Bn`              | BN                |
| `Brn`             | BRN               |
| `Brno`            | BRNO              |
| `Cl`              | CL                |
| `Cln`             | CLN               |
| `Cnpj`            | CNPJ              |
| `CorporateNumber` | CORPORATE_NUMBER  |
| `Cr`              | CR                |
| `Cuit`            | CUIT              |
| `Edrpou`          | EDRPOU            |
| `Ein`             | EIN               |
| `Hkbr`            | HKBR              |
| `Ini`             | INI               |
| `NationalId`      | NATIONAL_ID       |
| `Nib`             | NIB               |
| `Nid`             | NID               |
| `Nzbn`            | NZBN              |
| `Pan`             | PAN               |
| `Rfc`             | RFC               |
| `Rnc`             | RNC               |
| `Ruc`             | RUC               |
| `Rut`             | RUT               |
| `Tc`              | TC                |
| `Uen`             | UEN               |
| `Usci`            | USCI              |
| `Vat`             | VAT               |