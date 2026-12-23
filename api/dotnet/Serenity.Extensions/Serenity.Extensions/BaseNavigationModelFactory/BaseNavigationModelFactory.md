# BaseNavigationModelFactory constructor

Base navigation model factory that lists the navigation items that the user has permission for, and finds the one of the current page.

```csharp
protected BaseNavigationModelFactory(ITwoLevelCache cache, 
    IHttpContextAccessor httpContextAccessor, IPermissionService permissions, 
    IServiceProvider serviceProvider, ITypeSource typeSource, IUserAccessor userAccessor)
```

| parameter | description |
| --- | --- |
| cache | Cache |
| httpContextAccessor | HTTP context accessor |
| permissions | Permission service |
| serviceProvider | Service provider, for the navigation item sources |
| typeSource | Type source, with the navigation attributes |
| userAccessor | User accessor |

## See Also

* interface [ITwoLevelCache](../../../Serenity.Net.Core/Serenity.Abstractions/ITwoLevelCache.md)
* interface [IPermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* interface [IUserAccessor](../../../Serenity.Net.Core/Serenity.Abstractions/IUserAccessor.md)
* class [BaseNavigationModelFactory](../BaseNavigationModelFactory.md)