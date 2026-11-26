# PropertyItemsBundleScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A bundle of form and/or columns scripts in compact format, which only contains the scripts that the current user has permission for. A separate content is cached for each combination of accessible scripts via the cache suffix.

```csharp
public class PropertyItemsBundleScript : DynamicScript, ICacheSuffix
```

## Public Members

| name | description |
| --- | --- |
| [PropertyItemsBundleScript](PropertyItemsBundleScript/PropertyItemsBundleScript.md)(…) | Creates a new instance of the class. |
| [CacheSuffix](PropertyItemsBundleScript/CacheSuffix.md) { get; } | Gets a suffix identifying which permission checked scripts are accessible for the current user. Empty if no script requires a permission. |
| override [GetScript](PropertyItemsBundleScript/GetScript.md)() |  |

## See Also

* class [DynamicScript](./DynamicScript.md)
* interface [ICacheSuffix](../../Serenity.Net.Core/Serenity.Web/ICacheSuffix.md)
* **Source:** *[PropertyItemsBundleScript.cs](https://github.com/serenity-is/Serenity/blob/bbc37dd0921ed941646baa8f467277d37bfe09a8/src/services/DynamicScript/PropertyItemsBundleScript.cs)*