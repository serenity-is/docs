# LocalTextPermissionFilter class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Default implementation of [`ILocalTextPermissionFilter`](./ILocalTextPermissionFilter.md), see [`Enabled`](./LocalTextPermissionOptions/Enabled.md) for the rules.

```csharp
public class LocalTextPermissionFilter : ILocalTextPermissionFilter
```

## Public Members

| name | description |
| --- | --- |
| [LocalTextPermissionFilter](LocalTextPermissionFilter/LocalTextPermissionFilter.md)(…) | Creates a new instance of the class |
| [Model](LocalTextPermissionFilter/Model.md) { get; } | Gets the model, which is built on first access. |
| [GetCacheSuffix](LocalTextPermissionFilter/GetCacheSuffix.md)() |  |
| [GetKeyFilter](LocalTextPermissionFilter/GetKeyFilter.md)() |  |

## Protected Members

| name | description |
| --- | --- |
| virtual [BuildModel](LocalTextPermissionFilter/BuildModel.md)() | Builds the model from rows, forms, columns and nested local texts classes. |
| virtual [ShouldFilter](LocalTextPermissionFilter/ShouldFilter.md)() | Returns true if texts should be filtered for the current user, e.g. filtering is enabled, and the user does not have the [`UnfilteredPermission`](./LocalTextPermissionOptions/UnfilteredPermission.md). |

## See Also

* interface [ILocalTextPermissionFilter](./ILocalTextPermissionFilter.md)
* **Source:** *[LocalTextPermissionFilter.cs](https://github.com/serenity-is/Serenity/blob/master/src/web/DynamicScript/LocalTextPermissions/LocalTextPermissionFilter.cs)*