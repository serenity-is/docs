# DataTranslationsMigration.IsNeededIn method

Tells whether the table is needed in a database: whether a row type with a SharedLocalizationAttribute has a connection key that resolves to it, through the connection key fallbacks.

```csharp
public static bool IsNeededIn(string databaseKey, ITypeSource typeSource, 
    ISqlConnections sqlConnections)
```

| parameter | description |
| --- | --- |
| databaseKey | The connection key of the database a migration runner migrates. |
| typeSource | The type source to look for the row types in. |
| sqlConnections | The connections, for the connection key fallbacks. |

## See Also

* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* interface [ISqlConnections](../../../Serenity.Net.Services/Serenity.Data/ISqlConnections.md)
* class [DataTranslationsMigration](../DataTranslationsMigration.md)