# TranslationItem class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Represents a single translation entry in the translation grid.

```csharp
public class TranslationItem
```

## Public Members

| name | description |
| --- | --- |
| [BuiltInText](TranslationItem/BuiltInText.md) { get; set; } | The translation the application has in the target language under the user translation, which the target text goes back to when the user translation is removed. It is only set for an item with a user translation: an empty string when the application has no translation of it, and null when it is not known. |
| [CustomText](TranslationItem/CustomText.md) { get; set; } | The user-provided custom translation in the target language. |
| [HasTranslation](TranslationItem/HasTranslation.md) { get; set; } | Gets or sets a value indicating whether the item has a translation. |
| [Key](TranslationItem/Key.md) { get; set; } | The local text key. |
| [SourceText](TranslationItem/SourceText.md) { get; set; } | The text in the source language. |
| [TargetText](TranslationItem/TargetText.md) { get; set; } | The text in the target language. |
| [UserTranslated](TranslationItem/UserTranslated.md) { get; set; } | Gets or sets a value indicating whether the item was translated by a user. |

## See Also

* **Source:** *[TranslationItem.cs](https://github.com/serenity-is/Serenity/blob/864757a86731647d0663bdd1903006d778b3f118/common-features/src/extensions/Modules/Translation/TranslationItem.cs)*