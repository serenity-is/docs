# DataTranslationTable class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The names of the shared table that keeps the translations of the rows with a [`SharedLocalizationAttribute`](./SharedLocalizationAttribute.md), one row per record, field and language, in the database of those rows.

```csharp
public static class DataTranslationTable
```

## Public Members

| name | description |
| --- | --- |
| const [EntityIdGuid](DataTranslationTable/EntityIdGuid.md) | The ID of a record with a GUID ID. |
| const [EntityIdInt](DataTranslationTable/EntityIdInt.md) | The ID of a record with an integer ID. |
| const [EntityIdString](DataTranslationTable/EntityIdString.md) | The ID of a record with a string ID. |
| const [EntityIdStringSize](DataTranslationTable/EntityIdStringSize.md) | The size of [`EntityIdString`](./DataTranslationTable/EntityIdString.md). |
| const [EntityType](DataTranslationTable/EntityType.md) | The type of the record, the row identifier of its row, e.g. "Northwind.Region". |
| const [EntityTypeSize](DataTranslationTable/EntityTypeSize.md) | The size of [`EntityType`](./DataTranslationTable/EntityType.md). |
| const [FieldName](DataTranslationTable/FieldName.md) | The property name of the translated field. |
| const [FieldNameSize](DataTranslationTable/FieldNameSize.md) | The size of [`FieldName`](./DataTranslationTable/FieldName.md). |
| const [LanguageId](DataTranslationTable/LanguageId.md) | The language of the translation, e.g. "de" or "de-DE". |
| const [LanguageIdSize](DataTranslationTable/LanguageIdSize.md) | The size of [`LanguageId`](./DataTranslationTable/LanguageId.md). |
| static readonly [NoGuidId](DataTranslationTable/NoGuidId.md) | The value of [`EntityIdGuid`](./DataTranslationTable/EntityIdGuid.md) for a record whose ID is not a GUID. |
| const [NoIntId](DataTranslationTable/NoIntId.md) | The value of [`EntityIdInt`](./DataTranslationTable/EntityIdInt.md) for a record whose ID is not an integer. It is not reserved: a record with the ID zero is kept with it too, as the entity type tells the two apart. |
| const [NoStringId](DataTranslationTable/NoStringId.md) | The value of [`EntityIdString`](./DataTranslationTable/EntityIdString.md) for a record whose ID is not a string. It is not empty, as Oracle stores an empty string as null. |
| const [TableName](DataTranslationTable/TableName.md) | The name of the table. |
| const [TranslationId](DataTranslationTable/TranslationId.md) | The identity column. |
| const [UpdateDate](DataTranslationTable/UpdateDate.md) | The UTC time the translation was last changed. |
| const [UpdateUserId](DataTranslationTable/UpdateUserId.md) | The ID of the user who last changed the translation. |
| const [UpdateUsername](DataTranslationTable/UpdateUsername.md) | The username of the user who last changed the translation. |
| const [UpdateUsernameSize](DataTranslationTable/UpdateUsernameSize.md) | The size of [`UpdateUsername`](./DataTranslationTable/UpdateUsername.md). |
| const [Value](DataTranslationTable/Value.md) | The translation. |
| static [IdColumn](DataTranslationTable/IdColumn.md)(…) | Gets the name of the column that keeps the IDs of a kind. |
| static [Quoted](DataTranslationTable/Quoted.md)(…) | Gets the name of a column, in brackets, so that the dialect quotes it, e.g. for a database that is case sensitive. |

## Remarks

The ID of a record is in the column of its kind ([`EntityIdInt`](./DataTranslationTable/EntityIdInt.md), [`EntityIdGuid`](./DataTranslationTable/EntityIdGuid.md) or [`EntityIdString`](./DataTranslationTable/EntityIdString.md)), and the other two have the placeholders [`NoIntId`](./DataTranslationTable/NoIntId.md), [`NoGuidId`](./DataTranslationTable/NoGuidId.md) and [`NoStringId`](./DataTranslationTable/NoStringId.md), so that none of them is null and the unique index over them works the same way on every database. An entity type always has one kind of ID, so a placeholder never meets a real ID of the same entity type.

## See Also

* **Source:** *[DataTranslationTable.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/DataTranslationTable.cs)*