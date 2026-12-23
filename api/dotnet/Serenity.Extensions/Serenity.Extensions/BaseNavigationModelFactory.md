# BaseNavigationModelFactory class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Base navigation model factory that lists the navigation items that the user has permission for, and finds the one of the current page.

```csharp
public abstract class BaseNavigationModelFactory : INavigationModelFactory
```

| parameter | description |
| --- | --- |
| cache | Cache |
| httpContextAccessor | HTTP context accessor |
| permissions | Permission service |
| serviceProvider | Service provider, for the navigation item sources |
| typeSource | Type source, with the navigation attributes |
| userAccessor | User accessor |

## Public Members

| name | description |
| --- | --- |
| virtual [Create](BaseNavigationModelFactory/Create.md)() |  |
| static [FindActiveItem](BaseNavigationModelFactory/FindActiveItem.md)(…) | Finds the link of the page with an address, or else the one of the page that the address is a part of, e.g. the link "/Northwind/Order" for one of its records, "/Northwind/Order/11077". |

## Protected Members

| name | description |
| --- | --- |
| [BaseNavigationModelFactory](BaseNavigationModelFactory/BaseNavigationModelFactory.md)(…) | Base navigation model factory that lists the navigation items that the user has permission for, and finds the one of the current page. |
| virtual [GetCacheDuration](BaseNavigationModelFactory/GetCacheDuration.md)() | Gets the cache duration of the items. Default is zero, meaning they are cached until one of the group keys expires. |
| abstract [GetCacheGroupKey](BaseNavigationModelFactory/GetCacheGroupKey.md)() | Gets the cache group key that expires when the permissions of a user change, e.g. the generation key of the user permission row. The items also expire with ItemsGroupKey. |
| virtual [GetCacheKey](BaseNavigationModelFactory/GetCacheKey.md)() | Gets the cache key of the items for the current user. |
| virtual [GetNavigationItems](BaseNavigationModelFactory/GetNavigationItems.md)() | Gets the items for the current user, when they are not in the cache. |
| virtual [ToAbsolute](BaseNavigationModelFactory/ToAbsolute.md)(…) | Converts an address like "~/Northwind/Order" to an absolute path. Any other address is returned as it is. |

## See Also

* interface [INavigationModelFactory](../../Serenity.Net.Core/Serenity.Navigation/INavigationModelFactory.md)
* **Source:** *[BaseNavigationModelFactory.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Navigation/BaseNavigationModelFactory.cs)*