# IPasswordChangePolicy interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Decides whether a user can change or reset the password in the application, which the password pages ask, e.g. one that refuses the users of a directory, whose password is only copied from there, so a change here would soon be lost. See [`GetPasswordChangeDenial`](./PasswordChangePolicyExtensions/GetPasswordChangeDenial.md).

```csharp
public interface IPasswordChangePolicy
```

## Members

| name | description |
| --- | --- |
| [GetDenial](IPasswordChangePolicy/GetDenial.md)(…) | Gets why the user can't change the password here, or null when the user can. |

## See Also

* **Source:** *[IPasswordChangePolicy.cs](https://github.com/serenity-is/Serenity/blob/5bd9577eaf1e456565b5fad3b1cba2999e4445e0/common-features/src/extensions/Modules/Membership/PasswordActions/IPasswordChangePolicy.cs)*