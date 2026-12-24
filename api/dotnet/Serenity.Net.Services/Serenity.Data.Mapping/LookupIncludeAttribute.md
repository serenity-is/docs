# LookupIncludeAttribute class
**namespace:** *[Serenity.Data.Mapping](../README.md#serenity.data.mapping-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Marks the property so that it should be included in lookup by default.

```csharp
[AttributeUsage(AttributeTargets.Property)]
public sealed class LookupIncludeAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [LookupIncludeAttribute](LookupIncludeAttribute/LookupIncludeAttribute.md)() | The default constructor. |
| [IgnoreReadPermission](LookupIncludeAttribute/IgnoreReadPermission.md) { get; set; } | Set this to `true` to have the property in the lookup script of the row also when its read permission is not the one of the lookup. All users of a lookup script get the same content, so by default it leaves out such a property, including the name property, for everyone. With this, whoever can read the lookup sees its values, so use it only where that is intended. It doesn't change what the services return, and has no effect for the ones that are never selected, e.g. a password hash. |

## See Also

* **Source:** *[LookupIncludeAttribute.cs](https://github.com/serenity-is/Serenity/blob/b3adc253a58e7810c19fc0c4f537b09d0b0730c8/src/services/Data/Mapping/LookupIncludeAttribute.cs)*