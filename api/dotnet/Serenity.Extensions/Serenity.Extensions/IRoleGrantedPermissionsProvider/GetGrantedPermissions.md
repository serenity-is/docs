# IRoleGrantedPermissionsProvider.GetGrantedPermissions method

Gets the permission keys that any of the roles grants.

```csharp
public IEnumerable<string> GetGrantedPermissions(IEnumerable<string> roleIds)
```

| parameter | description |
| --- | --- |
| roleIds | The IDs of the roles, as strings. |

## Return Value

The permission keys, with the ones of the roles themselves, e.g. "Role:Board", which their members have.

## See Also

* interface [IRoleGrantedPermissionsProvider](../IRoleGrantedPermissionsProvider.md)