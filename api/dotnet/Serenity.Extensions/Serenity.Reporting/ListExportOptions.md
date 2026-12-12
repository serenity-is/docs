# ListExportOptions class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Options of [`ListExportFilter`](./ListExportFilter.md), which turns a List call into an Excel or CSV file, read from the "ListExport" section of the settings.

```csharp
public class ListExportOptions
```

## Public Members

| name | description |
| --- | --- |
| [ListExportOptions](ListExportOptions/ListExportOptions.md)() | The default constructor. |
| [Enabled](ListExportOptions/Enabled.md) { get; set; } | Whether List calls can be exported. When false, a List call that asks for an export is refused. Defaults to true. An endpoint or an action can turn it off for itself with [`ListExportAttribute`](./ListExportAttribute.md). |
| [MaxRows](ListExportOptions/MaxRows.md) { get; set; } | The most rows an export can have, as an export that is larger than that is refused rather than cut. Defaults to 100,000. Zero or less is no limit. |
| [Permission](ListExportOptions/Permission.md) { get; set; } | A permission that any export requires, in addition to the ones of the List call and of its columns. None by default. |
| const [SectionKey](ListExportOptions/SectionKey.md) | The default section key in appsettings.json |

## See Also

* **Source:** *[ListExportOptions.cs](https://github.com/serenity-is/Serenity/blob/1c565a8faeb060a2feb360f782a26353101f66c3/common-features/src/extensions/Modules/Reporting/ListExport/ListExportOptions.cs)*