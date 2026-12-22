# IPasswordHashService.Hash method

Hashes a password, with a new random salt each time.

```csharp
public PasswordHashResult Hash(string password)
```

| parameter | description |
| --- | --- |
| password | The password. |

## Return Value

The values for the hash and salt columns of the user.

## See Also

* struct [PasswordHashResult](../PasswordHashResult.md)
* interface [IPasswordHashService](../IPasswordHashService.md)