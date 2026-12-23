# PasswordMyAccountLinkProvider class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The link of the my account page to the page that changes the password, or sets one for a user who has none, e.g. one who signs in with an external provider, see IHasPassword. It has no address for a user who can't change it here, see [`IPasswordChangePolicy`](./IPasswordChangePolicy.md), only the reason.

```csharp
public class PasswordMyAccountLinkProvider : IMyAccountLinkProvider
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |
| localizer | The localizer of the texts. |
| policies | Tell whether the user can change the password here. |

## Public Members

| name | description |
| --- | --- |
| [PasswordMyAccountLinkProvider](PasswordMyAccountLinkProvider/PasswordMyAccountLinkProvider.md)(…) | The link of the my account page to the page that changes the password, or sets one for a user who has none, e.g. one who signs in with an external provider, see IHasPassword. It has no address for a user who can't change it here, see [`IPasswordChangePolicy`](./IPasswordChangePolicy.md), only the reason. |
| virtual [GetLinks](PasswordMyAccountLinkProvider/GetLinks.md)(…) |  |

## See Also

* interface [IMyAccountLinkProvider](./IMyAccountLinkProvider.md)
* **Source:** *[PasswordMyAccountLinkProvider.cs](https://github.com/serenity-is/Serenity/blob/5bd9577eaf1e456565b5fad3b1cba2999e4445e0/common-features/src/extensions/Modules/Membership/MyAccount/PasswordMyAccountLinkProvider.cs)*