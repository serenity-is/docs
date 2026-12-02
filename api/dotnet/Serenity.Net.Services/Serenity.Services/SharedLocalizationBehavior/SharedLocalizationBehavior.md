# SharedLocalizationBehavior constructor

Behavior for the rows with a [`SharedLocalizationAttribute`](../../Serenity.Data/SharedLocalizationAttribute.md), whose translations are in the shared [`DataTranslationTable`](../../Serenity.Data/DataTranslationTable.md): returns them on retrieve when the request includes the "Localizations" column, saves the ones in `SaveRequest.Localizations`, and removes them when a record is deleted, unless it is soft deleted.

```csharp
public SharedLocalizationBehavior(IOptions<UserEntityOptions>? userEntityOptions = null, 
    TimeProvider? timeProvider = null)
```

| parameter | description |
| --- | --- |
| userEntityOptions | The options of the user row, for the type of the user ID that changed a translation, or null for an integer ID. |
| timeProvider | The clock, or null for the system one. |

## See Also

* class [UserEntityOptions](../../Serenity.Data/UserEntityOptions.md)
* class [SharedLocalizationBehavior](../SharedLocalizationBehavior.md)