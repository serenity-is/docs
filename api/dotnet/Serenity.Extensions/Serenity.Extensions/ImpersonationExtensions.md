# ImpersonationExtensions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Tells whether a user is impersonated, and by whom.

```csharp
public static class ImpersonationExtensions
```

## Public Members

| name | description |
| --- | --- |
| const [RestrictedCode](ImpersonationExtensions/RestrictedCode.md) | The error code of an action that is not available while impersonating. |
| static [GetImpersonator](ImpersonationExtensions/GetImpersonator.md)(…) | Gets the identity of the user who impersonates the user of the principal, or null. |
| static [IsImpersonating](ImpersonationExtensions/IsImpersonating.md)(…) | Whether the user of the principal is impersonated by another user. |
| static [ValidateNotImpersonating](ImpersonationExtensions/ValidateNotImpersonating.md)(…) | Throws a validation error with the [`RestrictedCode`](./ImpersonationExtensions/RestrictedCode.md) code while the user is impersonated, e.g. for an action on the security of the account, which the impersonator should not do as the user. |

## See Also

* **Source:** *[ImpersonationExtensions.cs](https://github.com/serenity-is/Serenity/blob/84daa5b01968b657fa77edf0ab1aa21ae5ddd65d/common-features/src/extensions/Modules/Impersonation/ImpersonationExtensions.cs)*