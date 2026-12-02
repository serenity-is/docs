# SharedLocalizationBehavior class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Behavior for the rows with a [`SharedLocalizationAttribute`](../Serenity.Data/SharedLocalizationAttribute.md), whose translations are in the shared [`DataTranslationTable`](../Serenity.Data/DataTranslationTable.md): returns them on retrieve when the request includes the "Localizations" column, saves the ones in `SaveRequest.Localizations`, and removes them when a record is deleted, unless it is soft deleted.

```csharp
public class SharedLocalizationBehavior : BaseSaveDeleteBehaviorAsync, IDeleteBehaviorSync, 
    IImplicitBehavior, IRetrieveBehaviorAsync, IRetrieveBehaviorSync, ISaveBehaviorSync
```

| parameter | description |
| --- | --- |
| userEntityOptions | The options of the user row, for the type of the user ID that changed a translation, or null for an integer ID. |
| timeProvider | The clock, or null for the system one. |

## Public Members

| name | description |
| --- | --- |
| [SharedLocalizationBehavior](SharedLocalizationBehavior/SharedLocalizationBehavior.md)(…) | Behavior for the rows with a [`SharedLocalizationAttribute`](../Serenity.Data/SharedLocalizationAttribute.md), whose translations are in the shared [`DataTranslationTable`](../Serenity.Data/DataTranslationTable.md): returns them on retrieve when the request includes the "Localizations" column, saves the ones in `SaveRequest.Localizations`, and removes them when a record is deleted, unless it is soft deleted. |
| [ActivateFor](SharedLocalizationBehavior/ActivateFor.md)(…) |  |
| virtual [OnAfterSave](SharedLocalizationBehavior/OnAfterSave.md)(…) |  |
| override [OnAfterSaveAsync](SharedLocalizationBehavior/OnAfterSaveAsync.md)(…) |  |
| virtual [OnBeforeDelete](SharedLocalizationBehavior/OnBeforeDelete.md)(…) |  |
| override [OnBeforeDeleteAsync](SharedLocalizationBehavior/OnBeforeDeleteAsync.md)(…) |  |
| virtual [OnReturn](SharedLocalizationBehavior/OnReturn.md)(…) |  |
| virtual [OnReturnAsync](SharedLocalizationBehavior/OnReturnAsync.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| virtual [GetAudit](SharedLocalizationBehavior/GetAudit.md)(…) | Gets who changes the translations and when. |
| virtual [IsFieldEditable](SharedLocalizationBehavior/IsFieldEditable.md)(…) | Determines whether the field may be edited by the current user for the current operation, like the save handler does. A translation is only saved for such a field, so that the field permissions can't be bypassed by sending values under `SaveRequest.Localizations`. |

## See Also

* class [BaseSaveDeleteBehaviorAsync](./BaseSaveDeleteBehaviorAsync.md)
* interface [IDeleteBehaviorSync](./IDeleteBehaviorSync.md)
* interface [IImplicitBehavior](./IImplicitBehavior.md)
* interface [IRetrieveBehaviorAsync](./IRetrieveBehaviorAsync.md)
* interface [IRetrieveBehaviorSync](./IRetrieveBehaviorSync.md)
* interface [ISaveBehaviorSync](./ISaveBehaviorSync.md)
* **Source:** *[SharedLocalizationBehavior.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/SharedLocalizationBehavior.cs)*