# LocalizationRowTranslations class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Replaces the fields of rows with a [`LocalizationRowAttribute`](../Serenity.Data/LocalizationRowAttribute.md) that were loaded without the list handler, e.g. by a lookup script, with their translations in the localization table of the row, like [`ApplyTranslations`](../Serenity.Data/DataTranslationStore/ApplyTranslations.md) does for the rows with a [`SharedLocalizationAttribute`](../Serenity.Data/SharedLocalizationAttribute.md).

```csharp
public static class LocalizationRowTranslations
```

## Public Members

| name | description |
| --- | --- |
| static [Apply&lt;TRow&gt;](LocalizationRowTranslations/Apply.md)(…) | Replaces the localizable fields of the rows with their translations in the first of the languages that has one, with one query for all the rows. A field without a translation keeps its value. |

## See Also

* **Source:** *[LocalizationRowTranslations.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/LocalizationRowTranslations.cs)*