# PasswordMyAccountLinkProvider class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The link of the my account page to the page that changes the password, or sets one for a user who has none, e.g. one who signs in with an external provider, see IHasPassword.

```csharp
public class PasswordMyAccountLinkProvider : IMyAccountLinkProvider
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |
| localizer | The localizer of the texts. |

## Public Members

| name | description |
| --- | --- |
| [PasswordMyAccountLinkProvider](PasswordMyAccountLinkProvider/PasswordMyAccountLinkProvider.md)(…) | The link of the my account page to the page that changes the password, or sets one for a user who has none, e.g. one who signs in with an external provider, see IHasPassword. |
| virtual [GetLinks](PasswordMyAccountLinkProvider/GetLinks.md)(…) |  |

## See Also

* interface [IMyAccountLinkProvider](./IMyAccountLinkProvider.md)
* **Source:** *[PasswordMyAccountLinkProvider.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/Membership/MyAccount/PasswordMyAccountLinkProvider.cs)*