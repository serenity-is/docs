# DataTranslationStore.DeleteAll method

Removes all the translations of a record, e.g. when it is deleted.

```csharp
public static int DeleteAll(IDbConnection connection, SharedLocalizationInfo info, object id)
```

| parameter | description |
| --- | --- |
| connection | The connection to the database of the row. |
| info | The shared localization of the row. |
| id | The ID of the record. |

## Return Value

The number of the translations removed.

## See Also

* class [SharedLocalizationInfo](../SharedLocalizationInfo.md)
* class [DataTranslationStore](../DataTranslationStore.md)