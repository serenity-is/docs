# SharedLocalizationAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Keeps the translations of the row in the shared `loc_DataTranslations` table of its database, see [`DataTranslationTable`](./DataTranslationTable.md), instead of a localization table of its own like [`LocalizationRowAttribute`](./LocalizationRowAttribute.md). The fields to translate are the string table fields with a `[Localizable(true)]` attribute. The row must have an ID of type Int16, Int32, Int64, Guid or String.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class SharedLocalizationAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [SharedLocalizationAttribute](SharedLocalizationAttribute/SharedLocalizationAttribute.md)() | The default constructor. |
| [LocalizeListByDefault](SharedLocalizationAttribute/LocalizeListByDefault.md) { get; set; } | If set to true, the list handler (available in Pro.Extensions package) returns the translated values in the language of the user when `ListRequest.Localize` is not set, also in the fields of other rows whose `[Origin]` is a localizable field of this row. `ListRequest.Localize` must then be an empty string to get the original values. The lookup script of the row is translated too, once for each language. Leave it false when code finds the records by their text, e.g. a lookup item by its name. |

## Remarks

The table is created by the `DataTranslationsMigration` of Serenity.Extensions in each database that has such rows. The list handler returns the translations when the request asks for them (`ListRequest.Localize`, available with Pro.Extensions), also in the fields of other rows whose `[Origin]` is a localizable field of this row.

## See Also

* **Source:** *[SharedLocalizationAttribute.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/SharedLocalizationAttribute.cs)*