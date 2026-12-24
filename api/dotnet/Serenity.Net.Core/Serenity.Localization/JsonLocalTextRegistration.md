# JsonLocalTextRegistration class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Contains helper methods for registration of local texts in hierarchical or dictionary formatted JSON files.

```csharp
public static class JsonLocalTextRegistration
```

## Public Members

| name | description |
| --- | --- |
| static [AddFromNestedDictionary](JsonLocalTextRegistration/AddFromNestedDictionary.md)(…) | Adds translations from a hierarchical local text dictionary parsed from a JSON file. |
| static [AddJsonResourceTexts](JsonLocalTextRegistration/AddJsonResourceTexts.md)(…) | Adds JSON texts from embedded resources. (2 methods) |
| static [AddJsonTexts](JsonLocalTextRegistration/AddJsonTexts.md)(…) | Adds translations from JSON files at the specified path. File names in this directory should be in the format {anyprefix}.{languageID}.json where {languageID} is a language code like 'en', 'en-GB', etc. |
| static [IsValidLanguageId](JsonLocalTextRegistration/IsValidLanguageId.md)(…) | Returns true if the value has the form of a language ID that can be a part of a file name of texts: a language of two or three letters, with an optional script and region, e.g. "en", "en-GB", "fil", "zh-Hans", "sr-Latn-RS" or "es-419". The casing matters. |
| static [ParseLanguageIdFromPath](JsonLocalTextRegistration/ParseLanguageIdFromPath.md)(…) | Parses the language ID from the file path. A language of three letters without a script or region is only recognized after "texts", e.g. "site.texts.fil.json", as it could be any other word. |
| static [ProcessNestedDictionary&lt;TValue&gt;](JsonLocalTextRegistration/ProcessNestedDictionary.md)(…) | Converts translations from a hierarchical local text dictionary to a simple dictionary. |

## See Also

* **Source:** *[JsonLocalTextRegistration.cs](https://github.com/serenity-is/Serenity/blob/1df3e55e0c8252cd6dd9266ce96dd3cb4d3befc8/src/core/Localization/JsonLocalTextRegistration.cs)*