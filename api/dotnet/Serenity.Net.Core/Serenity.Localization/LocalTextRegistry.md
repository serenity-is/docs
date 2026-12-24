# LocalTextRegistry class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

The default [`ILocalTextRegistry`](../Serenity.Abstractions/ILocalTextRegistry.md) implementation.

```csharp
public class LocalTextRegistry : IBaseLanguage, IGetAllTexts, ILanguageFallbacks, 
    ILocalTextRegistry, IReloadTexts, IRemoveAll
```

## Public Members

| name | description |
| --- | --- |
| [LocalTextRegistry](LocalTextRegistry/LocalTextRegistry.md)() | The default constructor. |
| [BaseLanguageID](LocalTextRegistry/BaseLanguageID.md) { get; set; } |  |
| [SourceLanguages](LocalTextRegistry/SourceLanguages.md) { get; } |  |
| [Add](LocalTextRegistry/Add.md)(…) | Adds a local text entry to the registry. |
| [AddPending](LocalTextRegistry/AddPending.md)(…) | Adds a pending approval local text entry to the registry. These texts can only be seen while moderators are browsing the site. You can determine which users are moderators by implementing the `ILocalTextContext` interface and registering it through the service locator. |
| [AddSourceLanguage](LocalTextRegistry/AddSourceLanguage.md)(…) |  |
| [GetAllAvailableTextsInLanguage](LocalTextRegistry/GetAllAvailableTextsInLanguage.md)(…) | Gets all available text keys (that have a translation in the language or any of its language fallbacks) and their local texts. |
| [GetAllTextKeys](LocalTextRegistry/GetAllTextKeys.md)(…) | Gets all text keys that are currently registered in any language. |
| [GetAllTexts](LocalTextRegistry/GetAllTexts.md)(…) |  |
| [GetLanguageFallbacks](LocalTextRegistry/GetLanguageFallbacks.md)(…) |  |
| [ReloadTexts](LocalTextRegistry/ReloadTexts.md)(…) |  |
| [RemoveAll](LocalTextRegistry/RemoveAll.md)() | Removes all cached texts. To load them again while the application is used, prefer [`ReloadTexts`](./LocalTextRegistry/ReloadTexts.md), as there are no texts until they are loaded otherwise. |
| [SetLanguageFallback](LocalTextRegistry/SetLanguageFallback.md)(…) |  |
| [TryGet](LocalTextRegistry/TryGet.md)(…) | Converts the local text key to its representation in the requested language. Looks up the text in the requested language, its fallbacks, and the invariant language in order. If not found in any, `null` is returned. See [`SetLanguageFallback`](./LocalTextRegistry/SetLanguageFallback.md) for information about language fallbacks. |

## Remarks

This implementation also supports a "pending approval" mode. If your site needs some moderator approval before translations are published, you may put your site into this mode when some moderator is using the site by registering an ILocalTextContext provider. Thus, moderators can see unapproved texts while they are logged in to the site.

## See Also

* interface [ILocalTextRegistry](../Serenity.Abstractions/ILocalTextRegistry.md)
* interface [IRemoveAll](../Serenity.Abstractions/IRemoveAll.md)
* interface [IBaseLanguage](./IBaseLanguage.md)
* interface [IGetAllTexts](../Serenity.Abstractions/IGetAllTexts.md)
* interface [ILanguageFallbacks](../Serenity.Abstractions/ILanguageFallbacks.md)
* interface [IReloadTexts](./IReloadTexts.md)
* **Source:** *[LocalTextRegistry.cs](https://github.com/serenity-is/Serenity/blob/1df3e55e0c8252cd6dd9266ce96dd3cb4d3befc8/src/core/Localization/LocalTextRegistry.cs)*