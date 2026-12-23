# IUserGrantedPermissionsProvider.GetGrantedPermissions method

Gets the permission keys that a user is granted.

```csharp
public IEnumerable<string> GetGrantedPermissions(string userId)
```

| parameter | description |
| --- | --- |
| userId | The ID of the user. |

## Return Value

The permission keys, with the ones of the user's roles themselves, e.g. "Role:Board".

## See Also

* interface [IUserGrantedPermissionsProvider](../IUserGrantedPermissionsProvider.md)