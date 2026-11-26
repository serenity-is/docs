# ILocalTextPermissionFilter interface
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Filters the local texts sent to the client by the permissions of the current user.

```csharp
public interface ILocalTextPermissionFilter
```

## Members

| name | description |
| --- | --- |
| [GetCacheSuffix](ILocalTextPermissionFilter/GetCacheSuffix.md)() | Gets a cache suffix identifying which texts the current user may see. Users with the same suffix see the same texts. Empty when filtering is not enabled. |
| [GetKeyFilter](ILocalTextPermissionFilter/GetKeyFilter.md)() | Gets a predicate that returns true for the local text keys the current user may see, or null when filtering is not enabled. |

## See Also

* **Source:** *[ILocalTextPermissionFilter.cs](https://github.com/serenity-is/Serenity/blob/9cc251ffac6efcdd52562f63af91fb0f9fa79f43/src/web/DynamicScript/LocalTextPermissions/ILocalTextPermissionFilter.cs)*