# ListExportAttribute class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Changes how [`ListExportFilter`](./ListExportFilter.md) exports the List calls of an endpoint or of one of its actions, e.g. `[ListExport(false)]` to not allow it, or `[ListExport(Permission = "Northwind:Export")]` to require a permission for it. One on an action is used instead of one on its endpoint.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ListExportAttribute : Attribute
```

| parameter | description |
| --- | --- |
| enabled | Whether the List calls can be exported. |

## Public Members

| name | description |
| --- | --- |
| [ListExportAttribute](ListExportAttribute/ListExportAttribute.md)(…) | Changes how [`ListExportFilter`](./ListExportFilter.md) exports the List calls of an endpoint or of one of its actions, e.g. `[ListExport(false)]` to not allow it, or `[ListExport(Permission = "Northwind:Export")]` to require a permission for it. One on an action is used instead of one on its endpoint. |
| [Enabled](ListExportAttribute/Enabled.md) { get; } | Whether the List calls can be exported. |
| [MaxRows](ListExportAttribute/MaxRows.md) { get; set; } | The most rows an export can have, instead of [`MaxRows`](./ListExportOptions/MaxRows.md). Zero, the default, uses the options. |
| [Permission](ListExportAttribute/Permission.md) { get; set; } | A permission that an export requires, in addition to the ones of the List call and of its columns. |

## See Also

* **Source:** *[ListExportAttribute.cs](https://github.com/serenity-is/Serenity/blob/1c565a8faeb060a2feb360f782a26353101f66c3/common-features/src/extensions/Modules/Reporting/ListExport/ListExportAttribute.cs)*