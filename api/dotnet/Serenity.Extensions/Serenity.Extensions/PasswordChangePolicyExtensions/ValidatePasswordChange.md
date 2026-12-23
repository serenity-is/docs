# PasswordChangePolicyExtensions.ValidatePasswordChange method

Checks that the password of a user can be changed here, e.g. by an administrator.

```csharp
public static void ValidatePasswordChange(this IEnumerable<IPasswordChangePolicy>? policies, 
    IUserDefinition user, string field, ITextLocalizer? localizer)
```

| parameter | description |
| --- | --- |
| policies | The policies. |
| user | The user. |
| field | The name of the field with the password, for the error. |
| localizer | The localizer of the message. |

## Exceptions

| exception | condition |
| --- | --- |
| ValidationError | A policy refuses it. |

## See Also

* interface [IPasswordChangePolicy](../IPasswordChangePolicy.md)
* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [PasswordChangePolicyExtensions](../PasswordChangePolicyExtensions.md)