# IPermissionGrantValidator.GetDenials method

Gets which of the permissions the current user can't grant or revoke, and why, see [`GetDenial`](./GetDenial.md). Use it for many permissions, as the default validator reads the permissions of the user once at most for all of them.

```csharp
public IReadOnlyDictionary<string, PermissionGrantDenial> GetDenials(
    IEnumerable<string> permissionKeys)
```

| parameter | description |
| --- | --- |
| permissionKeys | The permission keys. |

## Return Value

The reasons by the permission key, ignoring its case, only of the ones that are denied.

## See Also

* enum [PermissionGrantDenial](../PermissionGrantDenial.md)
* interface [IPermissionGrantValidator](../IPermissionGrantValidator.md)