# IPermissionGrantValidator.GetUserDenial method

Gets why the current user can't change the account of a user, e.g. its password, two-factor authentication, username, email or status, or null when the user can: the account of the current user, or of a user whose permissions the current user could have granted all.

```csharp
public PermissionGrantDenial? GetUserDenial(IUserDefinition user)
```

| parameter | description |
| --- | --- |
| user | The user whose account it is. |

## Return Value

The reason, or null.

## See Also

* enum [PermissionGrantDenial](../PermissionGrantDenial.md)
* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* interface [IPermissionGrantValidator](../IPermissionGrantValidator.md)