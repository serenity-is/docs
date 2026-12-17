# AIAssistantIncludeAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Lets the assistant read, filter, sort, group and sum by the property of a row that has an [`AIAssistantDataAttribute`](./AIAssistantDataAttribute.md). Its values are sent to the provider of the model, only for the users who have the permission to read them. The ID and the name of the record are always included, so they don't need it. This feature is only available in premium app.

```csharp
[AttributeUsage(AttributeTargets.Property)]
public sealed class AIAssistantIncludeAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [AIAssistantIncludeAttribute](AIAssistantIncludeAttribute/AIAssistantIncludeAttribute.md)() | The default constructor. |
| [Description](AIAssistantIncludeAttribute/Description.md) { get; set; } | Gets or sets what the model should know about the values and can't tell from the title, in English, e.g. "Without the freight". |

## See Also

* **Source:** *[AIAssistantIncludeAttribute.cs](https://github.com/serenity-is/Serenity/blob/181c5f7cffabd29ee6e99c9079a31c2585ccb162/src/services/Data/Mapping/AIAssistantIncludeAttribute.cs)*