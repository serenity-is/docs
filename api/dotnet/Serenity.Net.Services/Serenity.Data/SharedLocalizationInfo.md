# SharedLocalizationInfo class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

What is known about the shared localization of a row type with a [`SharedLocalizationAttribute`](./SharedLocalizationAttribute.md): its entity type, the kind of its ID and its localizable fields. [`For`](./SharedLocalizationInfo/For.md) gives it, once per row type.

```csharp
public sealed class SharedLocalizationInfo
```

## Public Members

| name | description |
| --- | --- |
| static [For](SharedLocalizationInfo/For.md)(…) | Gets the shared localization of a row type, or null when it doesn't have a [`SharedLocalizationAttribute`](./SharedLocalizationAttribute.md). |
| [Attribute](SharedLocalizationInfo/Attribute.md) { get; } | The attribute of the row type. |
| [EntityType](SharedLocalizationInfo/EntityType.md) { get; } | The entity type the translations of the row are kept by, its row identifier, e.g. "Northwind.Region". |
| [Fields](SharedLocalizationInfo/Fields.md) { get; } | The localizable fields of the row. |
| [IdField](SharedLocalizationInfo/IdField.md) { get; } | The ID field of the row. |
| [IdKind](SharedLocalizationInfo/IdKind.md) { get; } | The kind of the ID of the row, which decides the column its ID is kept in. |
| [RowType](SharedLocalizationInfo/RowType.md) { get; } | The row type. |
| [FindField](SharedLocalizationInfo/FindField.md)(…) | Finds the localizable field that is kept by a name. |
| [GetFieldName](SharedLocalizationInfo/GetFieldName.md)(…) | Gets the name a field is kept by in the table, its property name, or null when it is not localizable. |
| [ToIdValue](SharedLocalizationInfo/ToIdValue.md)(…) | Converts an ID of the row to the value of its column in the table: a Int64, a Guid or a String. |

## See Also

* **Source:** *[SharedLocalizationInfo.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/SharedLocalizationInfo.cs)*