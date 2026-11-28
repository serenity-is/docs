# IRoleGrantedPermissionsProvider.GetGrantedPermissions method

Gets the permission keys that any of the roles grants.

```csharp
public IEnumerable<string> GetGrantedPermissions(IEnumerable<string> roleIds)
```

| parameter | description |
| --- | --- |
| roleIds | The IDs of the roles, as strings. |

## Return Value

The permission keys.

## See Also

* interface [IRoleGrantedPermissionsProvider](../IRoleGrantedPermissionsProvider.md)