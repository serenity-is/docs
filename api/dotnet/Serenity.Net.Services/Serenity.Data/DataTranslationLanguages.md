# DataTranslationLanguages class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Gives the languages the translations of [`DataTranslationTable`](./DataTranslationTable.md) are looked up in: a language, then its fallback languages, e.g. "de-DE" and then "de", without the invariant language.

```csharp
public static class DataTranslationLanguages
```

## Public Members

| name | description |
| --- | --- |
| static [Current](DataTranslationLanguages/Current.md)(…) | Gets the language of the current UI culture and its fallback languages. |
| static [For](DataTranslationLanguages/For.md)(…) | Gets a language and its fallback languages, in the order the translations are looked up in. |

## See Also

* **Source:** *[DataTranslationLanguages.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/DataTranslationLanguages.cs)*