# ImpersonationExtensions.ValidateNotImpersonating method

Throws a validation error with the [`RestrictedCode`](./RestrictedCode.md) code while the user is impersonated, e.g. for an action on the security of the account, which the impersonator should not do as the user.

```csharp
public static void ValidateNotImpersonating(this ClaimsPrincipal? user, ITextLocalizer? localizer)
```

| parameter | description |
| --- | --- |
| user | The principal. |
| localizer | The localizer of the message. |

## See Also

* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [ImpersonationExtensions](../ImpersonationExtensions.md)