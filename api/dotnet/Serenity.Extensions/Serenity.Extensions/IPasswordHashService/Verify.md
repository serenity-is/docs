# IPasswordHashService.Verify method

Checks a password against the values of the user. It takes about the same time for a user without a password, or when there is no user, whose values are given as null, so the time doesn't tell which users there are.

```csharp
public PasswordVerification Verify(string? password, string? hash, string? salt)
```

| parameter | description |
| --- | --- |
| password | The password that is typed. |
| hash | The value of the hash column. |
| salt | The value of the salt column. |

## See Also

* enum [PasswordVerification](../PasswordVerification.md)
* interface [IPasswordHashService](../IPasswordHashService.md)