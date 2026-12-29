# EntitySettings class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Global settings for entities.

```csharp
public static class EntitySettings
```

## Public Members

| name | description |
| --- | --- |
| static [AllowFieldNamesInRequests](EntitySettings/AllowFieldNamesInRequests.md) { get; set; } | Gets or sets whether requests can give a field by its column or field name, e.g. `customer_name`, even if it has a property, e.g. `CustomerName`. It is for the criteria, equality filters, sort orders, distinct fields and the quick search field of the list requests, and for the rows that are read from JSON. Default is false, so only the property name is accepted for such fields. Turn it on for an application that has stored criteria, reports or scripts with column names. |
| static [SetLocalAllowFieldNamesInRequests](EntitySettings/SetLocalAllowFieldNamesInRequests.md)(…) | Sets [`AllowFieldNamesInRequests`](./EntitySettings/AllowFieldNamesInRequests.md) for the current thread and async context. Useful for unit tests. |

## See Also

* **Source:** *[EntitySettings.cs](https://github.com/serenity-is/Serenity/blob/65f98a384a482081d5ceb3c18fbda0bb830557ad/src/services/Entity/Row/EntitySettings.cs)*