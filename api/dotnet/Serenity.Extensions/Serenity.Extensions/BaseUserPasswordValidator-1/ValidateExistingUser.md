# BaseUserPasswordValidator&lt;TUserRow&gt;.ValidateExistingUser method

Validates the password of a user that the application knows.

```csharp
protected virtual PasswordValidationResult ValidateExistingUser(ref string username, 
    string password, IPasswordUserDefinition user)
```

| parameter | description |
| --- | --- |
| username | The username, which is replaced with the one of the user |
| password | The password |
| user | The user |

## See Also

* enum [PasswordValidationResult](../../../Serenity.Net.Core/Serenity.ComponentModel/PasswordValidationResult.md)
* interface [IPasswordUserDefinition](../IPasswordUserDefinition.md)
* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)