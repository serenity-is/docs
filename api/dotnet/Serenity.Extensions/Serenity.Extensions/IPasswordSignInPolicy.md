# IPasswordSignInPolicy interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Decides whether a user can sign in with the password of the application, which the sign-in pages and services ask after the password is checked, e.g. one that refuses the users who are linked to an external provider, as the password would get around the sign-in of the provider. See [`GetPasswordSignInDenial`](./PasswordSignInPolicyExtensions/GetPasswordSignInDenial.md).

```csharp
public interface IPasswordSignInPolicy
```

## Members

| name | description |
| --- | --- |
| [GetDenial](IPasswordSignInPolicy/GetDenial.md)(…) | Gets why the user can't sign in with the password, or null when the user can. |

## See Also

* **Source:** *[IPasswordSignInPolicy.cs](https://github.com/serenity-is/Serenity/blob/master/common-features/src/extensions/Modules/Membership/PasswordSignIn/IPasswordSignInPolicy.cs)*