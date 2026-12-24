# EnumJsonConverter class
**namespace:** *[Serenity.JsonConverters](../README.md#serenity.jsonconverters-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Serializes enum values as numbers, and as names when they are the keys of a dictionary. Both numbers and names are accepted when deserializing.

```csharp
public class EnumJsonConverter : JsonConverterFactory
```

## Public Members

| name | description |
| --- | --- |
| [EnumJsonConverter](EnumJsonConverter/EnumJsonConverter.md)() | The default constructor. |
| static readonly [Instance](EnumJsonConverter/Instance.md) | The default instance of the [`EnumJsonConverter`](./EnumJsonConverter.md). |
| override [CanConvert](EnumJsonConverter/CanConvert.md)(…) |  |
| override [CreateConverter](EnumJsonConverter/CreateConverter.md)(…) |  |

## See Also

* **Source:** *[EnumJsonConverter.cs](https://github.com/serenity-is/Serenity/blob/1df3e55e0c8252cd6dd9266ce96dd3cb4d3befc8/src/core/Json/EnumJsonConverter.cs)*