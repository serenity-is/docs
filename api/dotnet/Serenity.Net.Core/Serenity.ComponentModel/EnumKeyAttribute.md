# EnumKeyAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Sets the enumeration key of an enum, or of a [`StringEnum`](../Serenity/StringEnum.md), which is used as the `Enums.<EnumKey>.<Name>` prefix of its member texts.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum)]
public class EnumKeyAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [EnumKeyAttribute](EnumKeyAttribute/EnumKeyAttribute.md)() | Initializes a new instance of the [`EnumKeyAttribute`](./EnumKeyAttribute.md) class with the key inferred from module attribute, if available and namespace. |
| [EnumKeyAttribute](EnumKeyAttribute/EnumKeyAttribute.md)(…) | Initializes a new instance of the [`EnumKeyAttribute`](./EnumKeyAttribute.md) class with the specified key. |
| [InferKey](EnumKeyAttribute/InferKey.md) { get; } | Gets a value indicating whether the key should be inferred. |
| [LazyLoadGroup](EnumKeyAttribute/LazyLoadGroup.md) { get; set; } | The group of a lazy loaded enum, see [`LazyLoadInclude`](./EnumKeyAttribute/LazyLoadInclude.md), whose types are loaded together in one chunk, like `LazyLoadInclude<"Group">` of a class. Setting it also makes the enum lazy loaded. |
| [LazyLoadInclude](EnumKeyAttribute/LazyLoadInclude.md) { get; set; } | Makes the enum loaded in the browser when it is first needed, by its key, like a class implementing the `LazyLoadInclude` marker of corelib, e.g. by an enum editor on a page whose scripts don't have the enum, like the Settings page. The server typings generator then generates it even if no other generated type uses it, and the lazy type loader of the project loads it. The layout needs `@Html.LazyTypes()`. Only for an enum, not a [`StringEnum`](../Serenity/StringEnum.md). |
| [Value](EnumKeyAttribute/Value.md) { get; } | Gets the enum key. |
| static [AutoEnumKeyFor](EnumKeyAttribute/AutoEnumKeyFor.md)(…) | Automatically generates an enum key for the specified type based on its module and name. |

## See Also

* **Source:** *[EnumKeyAttribute.cs](https://github.com/serenity-is/Serenity/blob/1df3e55e0c8252cd6dd9266ce96dd3cb4d3befc8/src/core/ComponentModel/Extensibility/EnumKeyAttribute.cs)*