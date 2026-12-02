# DataTranslationIdKind enumeration
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The kind of the ID of a row whose translations are in the shared table, which decides the column of [`DataTranslationTable`](./DataTranslationTable.md) its ID is kept in.

```csharp
public enum DataTranslationIdKind
```

## Values

| name | value | description |
| --- | --- | --- |
| Int | `0` | A Int16, Int32 or Int64 ID, in [`EntityIdInt`](./DataTranslationTable/EntityIdInt.md). |
| Guid | `1` | A Guid ID, in [`EntityIdGuid`](./DataTranslationTable/EntityIdGuid.md). |
| String | `2` | A String ID, in [`EntityIdString`](./DataTranslationTable/EntityIdString.md). |

## See Also

* **Source:** *[DataTranslationIdKind.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/DataTranslationIdKind.cs)*