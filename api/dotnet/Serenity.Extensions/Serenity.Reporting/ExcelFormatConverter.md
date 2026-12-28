# ExcelFormatConverter class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Converts the .NET formats of numbers and dates, e.g. the ones of DisplayFormatAttribute, to the ones of Excel.

```csharp
public static class ExcelFormatConverter
```

## Public Members

| name | description |
| --- | --- |
| static [Convert](ExcelFormatConverter/Convert.md)(…) | Converts a format. The standard formats, e.g. `n2` or `D`, are the ones of the current culture. The custom ones are mostly the same in Excel, so only what is different in them is converted. |

## See Also

* **Source:** *[ExcelFormatConverter.cs](https://github.com/serenity-is/Serenity/blob/63784500d99f0bc00d433fdb3379f279dd1d30cf/common-features/src/extensions/Modules/Reporting/DataReport/ExcelFormatConverter.cs)*