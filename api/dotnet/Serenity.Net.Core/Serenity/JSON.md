# JSON class
**namespace:** *[Serenity](../README.md#serenity-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Contains shortcuts to JSON serialization and deserialization methods, along with the default Serenity settings.

```csharp
public static class JSON
```

## Public Members

| name | description |
| --- | --- |
| static [Parse](JSON/Parse.md)(…) | Deserializes a JSON string to an object |
| static [Parse&lt;T&gt;](JSON/Parse.md)(…) | Deserializes a JSON string to an object |
| static [ParseTolerant](JSON/ParseTolerant.md)(…) | Deserializes a JSON string to an object, using more tolerant settings |
| static [ParseTolerant&lt;T&gt;](JSON/ParseTolerant.md)(…) | Deserializes a JSON string to an object, using more tolerant settings. |
| static [PopulateObject&lt;T&gt;](JSON/PopulateObject.md)(…) | Tries to populate an existing object similar to JsonConvert's PopulateObject. The properties with a JsonIgnoreAttribute and the ones without a public setter are ignored, unless they have a JsonIncludeAttribute. |
| static [Stringify](JSON/Stringify.md)(…) | Converts object to its JSON representation (2 methods) |
| static [StringifyIndented](JSON/StringifyIndented.md)(…) | Converts object to its JSON representation |
| static [ToJson](JSON/ToJson.md)(…) | Converts an object to its JSON representation (extension method for Stringify) |
| static class [Defaults](JSON.Defaults.md) | Contains default options for System.Text.Json serialization |

## See Also

* **Source:** *[Json.cs](https://github.com/serenity-is/Serenity/blob/a0f0aa1b6b32d98f970367c7994967eafc23839d/src/core/Json/Json.cs)*