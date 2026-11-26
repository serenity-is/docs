# DynamicScript.HasPermission method

Returns true if the current user has the [`Permission`](./Permission.md). Access is denied if no [`Permission`](./Permission.md) is set.

```csharp
public virtual bool HasPermission(IPermissionService permissions)
```

| parameter | description |
| --- | --- |
| permissions | Permission service |

## See Also

* interface [IPermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* class [DynamicScript](../DynamicScript.md)