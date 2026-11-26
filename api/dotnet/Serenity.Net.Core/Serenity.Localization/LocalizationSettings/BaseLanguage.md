# LocalizationSettings.BaseLanguage property

The base language of the application, "en" by default: the language of its invariant texts, which every language falls back to. The texts of code that is written in another language (see [`LocalTextLanguageAttribute`](../../Serenity.ComponentModel/LocalTextLanguageAttribute.md)) are registered for that language instead, and the text files of the base language, e.g. "texts.tr.json", for the invariant one.

```csharp
public string? BaseLanguage { get; set; }
```

## See Also

* class [LocalizationSettings](../LocalizationSettings.md)