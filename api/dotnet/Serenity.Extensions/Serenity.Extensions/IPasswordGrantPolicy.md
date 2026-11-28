# IPasswordGrantPolicy interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Refuses a sign-in with the password that can't ask the user anything more, e.g. the password grant of a token endpoint, which can't ask for a two-factor code or send the user to a page that sets something up. The [`IPasswordSignInPolicy`](./IPasswordSignInPolicy.md)s are asked first, see [`GetPasswordGrantDenial`](./PasswordGrantPolicyExtensions/GetPasswordGrantDenial.md). Register one with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IPasswordGrantPolicy, MyPolicy>())`.

```csharp
public interface IPasswordGrantPolicy
```

## Members

| name | description |
| --- | --- |
| [GetDenial](IPasswordGrantPolicy/GetDenial.md)(…) | Gets why the user can't get a token with the password, or null when the user can. |

## See Also

* **Source:** *[IPasswordGrantPolicy.cs](https://github.com/serenity-is/Serenity/blob/bc55e087b36b831879f7bcdcc119e10a798d0edb/common-features/src/extensions/Modules/Membership/PasswordSignIn/IPasswordGrantPolicy.cs)*