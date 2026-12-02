# DataTranslationStore.Load method

Loads the translations of a record.

```csharp
public static List<DataTranslation> Load(IDbConnection connection, SharedLocalizationInfo info, 
    object id)
```

| parameter | description |
| --- | --- |
| connection | The connection to the database of the row. |
| info | The shared localization of the row. |
| id | The ID of the record. |

## See Also

* record [DataTranslation](../DataTranslation.md)
* class [SharedLocalizationInfo](../SharedLocalizationInfo.md)
* class [DataTranslationStore](../DataTranslationStore.md)