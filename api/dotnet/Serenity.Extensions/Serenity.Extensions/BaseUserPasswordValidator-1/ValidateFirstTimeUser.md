# BaseUserPasswordValidator&lt;TUserRow&gt;.ValidateFirstTimeUser method

Validates the password of a user that the application doesn't know, who can only be in the directory.

```csharp
protected virtual PasswordValidationResult ValidateFirstTimeUser(ref string username, 
    string password)
```

| parameter | description |
| --- | --- |
| username | The username, which is replaced with the one of the directory |
| password | The password |

## See Also

* enum [PasswordValidationResult](../../../Serenity.Net.Core/Serenity.ComponentModel/PasswordValidationResult.md)
* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)