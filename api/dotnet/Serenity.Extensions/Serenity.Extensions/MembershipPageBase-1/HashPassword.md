# MembershipPageBase&lt;TUserRow&gt;.HashPassword method

Hashes a new password with the [`IPasswordHashService`](../IPasswordHashService.md) if it is registered, see `AddPasswordHashing`, else with [`GenerateSalt`](./GenerateSalt.md) and [`CalculateHash`](./CalculateHash.md), as an application that doesn't register it may not know how to check the hashes of the service.

```csharp
protected virtual PasswordHashResult HashPassword(string password, MembershipSettings settings)
```

| parameter | description |
| --- | --- |
| password | The password. |
| settings | The membership settings. |

## Return Value

The hash and the salt to save.

## See Also

* struct [PasswordHashResult](../PasswordHashResult.md)
* class [MembershipSettings](../MembershipSettings.md)
* class [MembershipPageBase&lt;TUserRow&gt;](../MembershipPageBase-1.md)