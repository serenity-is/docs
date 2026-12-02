# DataTranslationsMigration class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Creates the shared table of the translations of the rows with a SharedLocalizationAttribute, TableName. It has to be in the database of those rows, so that a list query can take the translations from it, so it targets no real database, [`DatabaseKey`](./DataTranslationsMigration/DatabaseKey.md): a migration runner requests its [`Tag`](./DataTranslationsMigration/Tag.md) for each database that needs it, see [`IsNeededIn`](./DataTranslationsMigration/IsNeededIn.md), and it runs once in each of them.

```csharp
public class DataTranslationsMigration : Migration
```

| parameter | description |
| --- | --- |
| userEntityOptions | The options of the user row, for the type of `UpdateUserId`. |

## Public Members

| name | description |
| --- | --- |
| [DataTranslationsMigration](DataTranslationsMigration/DataTranslationsMigration.md)(…) | Creates the shared table of the translations of the rows with a SharedLocalizationAttribute, TableName. It has to be in the database of those rows, so that a list query can take the translations from it, so it targets no real database, [`DatabaseKey`](./DataTranslationsMigration/DatabaseKey.md): a migration runner requests its [`Tag`](./DataTranslationsMigration/Tag.md) for each database that needs it, see [`IsNeededIn`](./DataTranslationsMigration/IsNeededIn.md), and it runs once in each of them. |
| override [Down](DataTranslationsMigration/Down.md)() |  |
| override [Up](DataTranslationsMigration/Up.md)() |  |
| const [DatabaseKey](DataTranslationsMigration/DatabaseKey.md) | The placeholder database key the migration targets. No connection has it. |
| static readonly [Tag](DataTranslationsMigration/Tag.md) | The tag that a migration runner requests in a database to create the table there, e.g. `db:DataTranslations`. |
| static [IsNeededIn](DataTranslationsMigration/IsNeededIn.md)(…) | Tells whether the table is needed in a database: whether a row type with a SharedLocalizationAttribute has a connection key that resolves to it, through the connection key fallbacks. |

## See Also

* **Source:** *[DataTranslationsMigration.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/common-features/src/extensions/Modules/DataTranslations/DataTranslationsMigration.cs)*