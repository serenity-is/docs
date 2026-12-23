# IPermissionGrantValidator.ValidateGrants method

Throws a validation error when the current user can't grant or revoke one of the permissions, or, when one of them is sensitive (see [`IsSensitive`](./IsSensitive.md)), has not confirmed the password lately, with the "RequiresElevation" code, which a page handles by asking for the password and calling the service again.

```csharp
public void ValidateGrants(IEnumerable<string> permissionKeys)
```

| parameter | description |
| --- | --- |
| permissionKeys | The permissions that change, e.g. the ones granted to a role and the ones removed. When a role is given or taken, they are its permissions and its key, e.g. "Role:Board", which its members have. |

## See Also

* interface [IPermissionGrantValidator](../IPermissionGrantValidator.md)