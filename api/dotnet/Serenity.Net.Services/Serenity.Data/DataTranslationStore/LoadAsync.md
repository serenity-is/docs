# DataTranslationStore.LoadAsync method

Loads the translations of a record.

```csharp
public static Task<List<DataTranslation>> LoadAsync(IDbConnection connection, 
    SharedLocalizationInfo info, object id, CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| connection | The connection to the database of the row. |
| info | The shared localization of the row. |
| id | The ID of the record. |
| cancellationToken | The cancellation token. |

## See Also

* record [DataTranslation](../DataTranslation.md)
* class [SharedLocalizationInfo](../SharedLocalizationInfo.md)
* class [DataTranslationStore](../DataTranslationStore.md)