# LocalTextPermissionFilter constructor

Creates a new instance of the class

```csharp
public LocalTextPermissionFilter(IOptions<LocalTextPermissionOptions> options, 
    ITypeSource typeSource, IPermissionService permissions, IServiceProvider serviceProvider, 
    IHttpContextAccessor? httpContextAccessor = null)
```

| parameter | description |
| --- | --- |
| options | Options |
| typeSource | Type source to find rows, forms, columns and nested local texts |
| permissions | Permission service |
| serviceProvider | Service provider, used to get property items of forms and columns |
| httpContextAccessor | HTTP context accessor, used to determine the permissions of the current user once per request |

## See Also

* class [LocalTextPermissionOptions](../LocalTextPermissionOptions.md)
* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* interface [IPermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* class [LocalTextPermissionFilter](../LocalTextPermissionFilter.md)