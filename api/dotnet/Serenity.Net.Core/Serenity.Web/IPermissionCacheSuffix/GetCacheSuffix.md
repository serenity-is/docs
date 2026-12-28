# IPermissionCacheSuffix.GetCacheSuffix method

Gets the same value as [`CacheSuffix`](../ICacheSuffix/CacheSuffix.md) by checking the permissions with a given service.

```csharp
public string GetCacheSuffix(IPermissionService permissions)
```

| parameter | description |
| --- | --- |
| permissions | The permission service, which gives the same answers as the one of the script. |

## See Also

* interface [IPermissionService](../../Serenity.Abstractions/IPermissionService.md)
* interface [IPermissionCacheSuffix](../IPermissionCacheSuffix.md)