# LocalizationSettings class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

The localization settings of an application, from the "Localization" section of its configuration.

```csharp
public class LocalizationSettings
```

## Public Members

| name | description |
| --- | --- |
| [LocalizationSettings](LocalizationSettings/LocalizationSettings.md)() | The default constructor. |
| [BaseLanguage](LocalizationSettings/BaseLanguage.md) { get; set; } | The base language of the application, "en" by default: the language of its invariant texts, which every language falls back to. The texts of code that is written in another language (see [`LocalTextLanguageAttribute`](../Serenity.ComponentModel/LocalTextLanguageAttribute.md)) are registered for that language instead, and the text files of the base language, e.g. "texts.tr.json", for the invariant one. |
| [DefaultLanguage](LocalizationSettings/DefaultLanguage.md) { get; set; } | The language that a user sees who has not chosen one, and whose browser asks for none of the supported ones. The base language when not set. |
| const [SectionKey](LocalizationSettings/SectionKey.md) | The default section key, "Localization". |

## See Also

* **Source:** *[LocalizationSettings.cs](https://github.com/serenity-is/Serenity/blob/c8a492e7ad46c05dbf617811972eb13279e91644/src/core/Localization/LocalizationSettings.cs)*