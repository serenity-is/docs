# BasePermissionKeyLister.IsPrivatePermission method

Checks whether a permission is private: one that the permission service decides by itself, so it is not listed, and can't be granted (see [`ValidateListed`](../IPermissionGrantValidator/ValidateListed.md)). By default, the ones that start with "ImpersonateAs", as [`BasePermissionService`](../BasePermissionService.md) decides those for the super admins.

```csharp
protected virtual bool IsPrivatePermission(string key)
```

| parameter | description |
| --- | --- |
| key | The permission key. |

## See Also

* class [BasePermissionKeyLister](../BasePermissionKeyLister.md)