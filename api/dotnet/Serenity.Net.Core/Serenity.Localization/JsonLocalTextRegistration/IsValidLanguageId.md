# JsonLocalTextRegistration.IsValidLanguageId method

Returns true if the value has the form of a language ID that can be a part of a file name of texts: a language of two or three letters, with an optional script and region, e.g. "en", "en-GB", "fil", "zh-Hans", "sr-Latn-RS" or "es-419". The casing matters.

```csharp
public static bool IsValidLanguageId(string? languageId)
```

| parameter | description |
| --- | --- |
| languageId | The language ID. |

## See Also

* class [JsonLocalTextRegistration](../JsonLocalTextRegistration.md)