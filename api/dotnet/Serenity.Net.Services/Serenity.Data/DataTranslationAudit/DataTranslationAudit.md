# DataTranslationAudit constructor

Who changes a translation in [`DataTranslationTable`](../DataTranslationTable.md) and when.

```csharp
public DataTranslationAudit(DateTime Date, object? UserId, string? Username)
```

| parameter | description |
| --- | --- |
| Date | The UTC time of the change. |
| UserId | The ID of the user, in the type of the ID of the user row, or null. |
| Username | The username of the user, or null. |

## See Also

* record [DataTranslationAudit](../DataTranslationAudit.md)