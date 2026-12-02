# DataTranslationsMigration constructor

Creates the shared table of the translations of the rows with a SharedLocalizationAttribute, TableName. It has to be in the database of those rows, so that a list query can take the translations from it, so it targets no real database, [`DatabaseKey`](./DatabaseKey.md): a migration runner requests its [`Tag`](./Tag.md) for each database that needs it, see [`IsNeededIn`](./IsNeededIn.md), and it runs once in each of them.

```csharp
public DataTranslationsMigration(IOptions<UserEntityOptions>? userEntityOptions = null)
```

| parameter | description |
| --- | --- |
| userEntityOptions | The options of the user row, for the type of `UpdateUserId`. |

## See Also

* class [UserEntityOptions](../../../Serenity.Net.Services/Serenity.Data/UserEntityOptions.md)
* class [DataTranslationsMigration](../DataTranslationsMigration.md)