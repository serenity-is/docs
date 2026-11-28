# IPermissionGrantValidator.GetDenial method

Gets why the current user can't grant or revoke a permission, also checking the permissions that it implies, or null when the user can.

```csharp
public PermissionGrantDenial? GetDenial(string permissionKey)
```

| parameter | description |
| --- | --- |
| permissionKey | The permission key. |

## Return Value

The reason, or null.

## See Also

* enum [PermissionGrantDenial](../PermissionGrantDenial.md)
* interface [IPermissionGrantValidator](../IPermissionGrantValidator.md)