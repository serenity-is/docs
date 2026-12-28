# TranslationListRequest class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The request model for listing translations.

```csharp
public class TranslationListRequest : ListRequest
```

## Public Members

| name | description |
| --- | --- |
| [TranslationListRequest](TranslationListRequest/TranslationListRequest.md)() | The default constructor. |
| [Keys](TranslationListRequest/Keys.md) { get; set; } | The keys to list, e.g. the ones that were just saved, or null for all of them. The response has no [`KeysByAssembly`](./TranslationListResponse/KeysByAssembly.md) then. |
| [SourceLanguageID](TranslationListRequest/SourceLanguageID.md) { get; set; } | The source language ID. |
| [TargetLanguageID](TranslationListRequest/TargetLanguageID.md) { get; set; } | The target language ID. |

## See Also

* class [ListRequest](../../Serenity.Net.Services/Serenity.Services/ListRequest.md)
* **Source:** *[TranslationListRequest.cs](https://github.com/serenity-is/Serenity/blob/c57ca81fde7147e85fcbe551edeb416689c627c5/common-features/src/extensions/Modules/Translation/TranslationListRequest.cs)*