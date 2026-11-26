# IBaseLanguage interface
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

A text registry that knows the base language of the application, i.e. the language of its invariant texts. The texts added for the base language are stored as invariant ones, and the texts of the code that is written in another language (see [`LocalTextLanguageAttribute`](../Serenity.ComponentModel/LocalTextLanguageAttribute.md)) are looked up in that language when the invariant language has none, e.g. an English text of a feature that the Turkish base language has no translation of.

```csharp
public interface IBaseLanguage
```

## Members

| name | description |
| --- | --- |
| [BaseLanguageID](IBaseLanguage/BaseLanguageID.md) { get; set; } | The base language, e.g. "tr", or null when it is not set, which is taken as English, the language of the texts of Serenity, without the English texts being stored as invariant ones. |
| [SourceLanguages](IBaseLanguage/SourceLanguages.md) { get; } | The languages that texts of the code are written in besides the base language. |
| [AddSourceLanguage](IBaseLanguage/AddSourceLanguage.md)(…) | Adds a language that texts of the code are written in besides the base language, which a text that the invariant language has none of is looked up in. |

## See Also

* **Source:** *[IBaseLanguage.cs](https://github.com/serenity-is/Serenity/blob/c8a492e7ad46c05dbf617811972eb13279e91644/src/core/Localization/IBaseLanguage.cs)*