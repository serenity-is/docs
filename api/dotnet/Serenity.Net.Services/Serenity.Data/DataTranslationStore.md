# DataTranslationStore class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Reads and writes the translations of the records of rows with a [`SharedLocalizationAttribute`](./SharedLocalizationAttribute.md) in [`DataTranslationTable`](./DataTranslationTable.md), on the connection of their database.

```csharp
public static class DataTranslationStore
```

## Public Members

| name | description |
| --- | --- |
| static [ApplyTranslations&lt;TRow&gt;](DataTranslationStore/ApplyTranslations.md)(…) | Replaces the localizable fields of rows that were loaded without the list handler, e.g. with `connection.List` in a custom service, with their translations in the first of the languages that has one, with one query for all the rows. A field without a translation keeps its value. |
| static [ApplyTranslationsAsync&lt;TRow&gt;](DataTranslationStore/ApplyTranslationsAsync.md)(…) | Replaces the localizable fields of rows that were loaded without the list handler, e.g. with `connection.List` in a custom service, with their translations in the first of the languages that has one, with one query for all the rows. A field without a translation keeps its value. |
| static [DeleteAll](DataTranslationStore/DeleteAll.md)(…) | Removes all the translations of a record, e.g. when it is deleted. |
| static [DeleteAllAsync](DataTranslationStore/DeleteAllAsync.md)(…) | Removes all the translations of a record, e.g. when it is deleted. |
| static [Load](DataTranslationStore/Load.md)(…) | Loads the translations of a record. |
| static [LoadAsync](DataTranslationStore/LoadAsync.md)(…) | Loads the translations of a record. |
| static [Set](DataTranslationStore/Set.md)(…) | Sets the translation of a field of a record, or removes it when the value is null or white space. |
| static [SetAsync](DataTranslationStore/SetAsync.md)(…) | Sets the translation of a field of a record, or removes it when the value is null or white space. |

## See Also

* **Source:** *[DataTranslationStore.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/DataTranslationStore.cs)*