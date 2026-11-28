# IPermissionGrantValidator.IsSensitive method

Whether a permission is sensitive: one that is not grantable by anyone who manages permissions, by itself or by a permission that it implies, which needs the user to confirm the password to grant or revoke (see [`IElevationHandler`](../../Serenity.Abstractions/IElevationHandler.md)), also a super admin.

```csharp
public bool IsSensitive(string permissionKey)
```

| parameter | description |
| --- | --- |
| permissionKey | The permission key. |

## See Also

* interface [IPermissionGrantValidator](../IPermissionGrantValidator.md)