# IPermissionGrantValidator.ValidateListed method

Throws a validation error when one of the permissions is not one that the application lists with its IPermissionKeyLister, e.g. a private one like "ImpersonateAs" that the permission service decides by itself, a marker like "*", a role key like "Role:Administrators", which would give the permissions of a role without being a member, or a typo. It applies to super admins too. Only the permissions that are added need it, so ones that are no longer listed, e.g. of a removed module, can still be removed.

```csharp
public void ValidateListed(IEnumerable<string> permissionKeys)
```

| parameter | description |
| --- | --- |
| permissionKeys | The permissions that are added, e.g. to a role. |

## See Also

* interface [IPermissionGrantValidator](../IPermissionGrantValidator.md)