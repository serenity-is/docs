# AIAssistantDataAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Lets the assistant read the records of the entity for the users who can read them, to answer their questions. The records come from the list handler of the row, with the permissions of the user. What only the endpoint of the row has, e.g. another permission on its action, does not apply, so don't add it to a row like that.

The values of its ID, its name, and the properties with [`AIAssistantIncludeAttribute`](./AIAssistantIncludeAttribute.md) are sent to the provider of the model. The other ones are not used in any way.

This feature is only available in premium app.

```csharp
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class AIAssistantDataAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [AIAssistantDataAttribute](AIAssistantDataAttribute/AIAssistantDataAttribute.md)() | The default constructor. |
| [Description](AIAssistantDataAttribute/Description.md) { get; set; } | Gets or sets what the model should know about the records, in English, e.g. "An order is late when it has no shipped date and its required date has passed." What is about a single field can be in the one of its [`AIAssistantIncludeAttribute`](./AIAssistantIncludeAttribute.md). |

## See Also

* **Source:** *[AIAssistantDataAttribute.cs](https://github.com/serenity-is/Serenity/blob/181c5f7cffabd29ee6e99c9079a31c2585ccb162/src/services/Data/Mapping/AIAssistantDataAttribute.cs)*