# MyAccountLink class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A link of the my account page, to a page where the user manages something of the account, e.g. the password or the two-factor authentication, which an [`IMyAccountLinkProvider`](./IMyAccountLinkProvider.md) gives.

```csharp
public class MyAccountLink
```

## Public Members

| name | description |
| --- | --- |
| [MyAccountLink](MyAccountLink/MyAccountLink.md)() | The default constructor. |
| [Description](MyAccountLink/Description.md) { get; set; } | What it is for, localized. |
| [Icon](MyAccountLink/Icon.md) { get; set; } | The icon class, e.g. "fa fa-key". |
| [Key](MyAccountLink/Key.md) { get; set; } | A key, e.g. "Password", to find it, e.g. in a test or the styles. |
| [Order](MyAccountLink/Order.md) { get; set; } | The order among the others, the lowest first. |
| [State](MyAccountLink/State.md) { get; set; } | The state, which the badge shows, see [`StateText`](./MyAccountLink/StateText.md). |
| [StateText](MyAccountLink/StateText.md) { get; set; } | The text of the badge, localized, e.g. "On". |
| [Title](MyAccountLink/Title.md) { get; set; } | The title, localized. |
| [Url](MyAccountLink/Url.md) { get; set; } | The address of the page, e.g. "~/Account/ChangePassword", or null when there is nothing to manage here. |

## See Also

* **Source:** *[MyAccountLink.cs](https://github.com/serenity-is/Serenity/blob/5bd9577eaf1e456565b5fad3b1cba2999e4445e0/common-features/src/extensions/Modules/Membership/MyAccount/MyAccountLink.cs)*