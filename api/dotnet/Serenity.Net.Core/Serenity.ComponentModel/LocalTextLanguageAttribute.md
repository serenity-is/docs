# LocalTextLanguageAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Tells the language that the texts in the code of an assembly are written in, e.g. its display names, nested local texts and enum descriptions. Those texts are registered for the invariant language when it is the base language of the application (see [`BaseLanguage`](../Serenity.Localization/LocalizationSettings/BaseLanguage.md)), and for this language otherwise. The texts of an assembly without this attribute are taken to be in the base language.

```csharp
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class LocalTextLanguageAttribute : Attribute
```

| parameter | description |
| --- | --- |
| languageID | The language ID, e.g. "en". |

## Public Members

| name | description |
| --- | --- |
| [LocalTextLanguageAttribute](LocalTextLanguageAttribute/LocalTextLanguageAttribute.md)(…) | Tells the language that the texts in the code of an assembly are written in, e.g. its display names, nested local texts and enum descriptions. Those texts are registered for the invariant language when it is the base language of the application (see [`BaseLanguage`](../Serenity.Localization/LocalizationSettings/BaseLanguage.md)), and for this language otherwise. The texts of an assembly without this attribute are taken to be in the base language. |
| [LanguageID](LocalTextLanguageAttribute/LanguageID.md) { get; } | The language ID, e.g. "en". |

## Examples

```csharp
[assembly: LocalTextLanguage("en")]
```

## See Also

* **Source:** *[LocalTextLanguageAttribute.cs](https://github.com/serenity-is/Serenity/blob/c8a492e7ad46c05dbf617811972eb13279e91644/src/core/ComponentModel/Extensibility/LocalTextLanguageAttribute.cs)*