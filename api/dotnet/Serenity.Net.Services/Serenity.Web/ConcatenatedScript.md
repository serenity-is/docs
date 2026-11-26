# ConcatenatedScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A dynamic script that is formed from the concatenation of other scripts. Parts that the current user does not have permission for are not included, and the cache suffix varies based on which parts are included, so that a separate content is cached for each such combination.

```csharp
public class ConcatenatedScript : DynamicScript, ICacheSuffix
```

| parameter | description |
| --- | --- |
| parts | The script parts. |
| separator | The separator. |

## Public Members

| name | description |
| --- | --- |
| [ConcatenatedScript](ConcatenatedScript/ConcatenatedScript.md)(…) | A dynamic script that is formed from the concatenation of other scripts. Parts that the current user does not have permission for are not included, and the cache suffix varies based on which parts are included, so that a separate content is cached for each such combination. (2 constructors) |
| [CacheSuffix](ConcatenatedScript/CacheSuffix.md) { get; } | Gets a cache suffix that identifies which parts are included for the current user, combined with the cache suffixes of the parts themselves. Empty if no part has a permission check or a cache suffix. |
| override [GetScript](ConcatenatedScript/GetScript.md)() |  |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | Script parts are null. |

## Remarks

Creates a new instance of the class.

## See Also

* class [DynamicScript](./DynamicScript.md)
* interface [ICacheSuffix](../../Serenity.Net.Core/Serenity.Web/ICacheSuffix.md)
* **Source:** *[ConcatenatedScript.cs](https://github.com/serenity-is/Serenity/blob/bbc37dd0921ed941646baa8f467277d37bfe09a8/src/services/DynamicScript/ConcatenatedScript.cs)*