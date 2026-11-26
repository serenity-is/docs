# ReportValueKind enumeration
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The kind of a value in a report, which decides how it is formatted when its column has no format of its own.

```csharp
public enum ReportValueKind
```

## Values

| name | value | description |
| --- | --- | --- |
| Default | `0` | The kind is decided by the data type of the value. |
| Text | `1` | A text. |
| Integer | `2` | A whole number. |
| Number | `3` | A number with decimals. |
| Money | `4` | An amount of money. |
| Percent | `5` | A ratio, e.g. 0.25 for 25%. |
| Date | `6` | A date without a time. |
| DateTime | `7` | A date with a time. |

## See Also

* **Source:** *[ReportValueKind.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/DataReport/ReportValueKind.cs)*