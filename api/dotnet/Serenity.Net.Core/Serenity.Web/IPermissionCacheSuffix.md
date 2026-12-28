# IPermissionCacheSuffix interface
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Optionally implemented by the scripts whose [`CacheSuffix`](./ICacheSuffix/CacheSuffix.md) depends on many permissions, so that they can be checked with a service that remembers the answers while the suffixes of several scripts are read.

```csharp
public interface IPermissionCacheSuffix : ICacheSuffix
```

## Members

| name | description |
| --- | --- |
| [GetCacheSuffix](IPermissionCacheSuffix/GetCacheSuffix.md)(…) | Gets the same value as [`CacheSuffix`](./ICacheSuffix/CacheSuffix.md) by checking the permissions with a given service. |

## See Also

* interface [ICacheSuffix](./ICacheSuffix.md)
* **Source:** *[IPermissionCacheSuffix.cs](https://github.com/serenity-is/Serenity/blob/61fb9157a52d9008152d2ccd29b1dce41c513259/src/core/DynamicScript/IPermissionCacheSuffix.cs)*