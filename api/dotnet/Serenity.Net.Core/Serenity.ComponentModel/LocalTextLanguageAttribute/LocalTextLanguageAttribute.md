# LocalTextLanguageAttribute constructor

Tells the language that the texts in the code of an assembly are written in, e.g. its display names, nested local texts and enum descriptions. Those texts are registered for the invariant language when it is the base language of the application (see [`BaseLanguage`](../../Serenity.Localization/LocalizationSettings/BaseLanguage.md)), and for this language otherwise. The texts of an assembly without this attribute are taken to be in the base language.

```csharp
public LocalTextLanguageAttribute(string languageID)
```

| parameter | description |
| --- | --- |
| languageID | The language ID, e.g. "en". |

## Examples

```csharp
[assembly: LocalTextLanguage("en")]
```

## See Also

* class [LocalTextLanguageAttribute](../LocalTextLanguageAttribute.md)