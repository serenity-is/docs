# DataTranslationAudit record
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Who changes a translation in [`DataTranslationTable`](./DataTranslationTable.md) and when.

```csharp
public record DataTranslationAudit
```

## Public Members

| name | description |
| --- | --- |
| [DataTranslationAudit](DataTranslationAudit/DataTranslationAudit.md)(…) | Who changes a translation in [`DataTranslationTable`](./DataTranslationTable.md) and when. |
| [Date](DataTranslationAudit/Date.md) { get; set; } | The UTC time of the change. |
| [UserId](DataTranslationAudit/UserId.md) { get; set; } | The ID of the user, in the type of the ID of the user row, or null. |
| [Username](DataTranslationAudit/Username.md) { get; set; } | The username of the user, or null. |

## See Also

* **Source:** *[DataTranslationAudit.cs](https://github.com/serenity-is/Serenity/blob/bf8589f769b17635df53eef14b3d92c70aa4dc16/src/services/RequestHandlers/IntegratedFeatures/Localization/DataTranslationAudit.cs)*