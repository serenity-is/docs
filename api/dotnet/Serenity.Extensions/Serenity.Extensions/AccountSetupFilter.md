# AccountSetupFilter class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Keeps a signed in user who must still set up the account, e.g. change a password that an administrator set, from the application until it is done, by the first [`IAccountSetupRequirement`](./IAccountSetupRequirement.md) that the user must do: a page redirects to the page that does it, and a service fails with the [`SetupRequiredCode`](./AccountSetupFilter/SetupRequiredCode.md) error code, whose arguments are the path of that page, which a page handles by going there. The actions with [`AllowDuringAccountSetupAttribute`](./AllowDuringAccountSetupAttribute.md) are allowed. It is checked on each request, so a requirement takes effect at once, and ends when it is done.

```csharp
public class AccountSetupFilter : IAuthorizationFilter
```

| parameter | description |
| --- | --- |
| requirements | The requirements. |
| localizer | The localizer of the messages. |

## Public Members

| name | description |
| --- | --- |
| [AccountSetupFilter](AccountSetupFilter/AccountSetupFilter.md)(…) | Keeps a signed in user who must still set up the account, e.g. change a password that an administrator set, from the application until it is done, by the first [`IAccountSetupRequirement`](./IAccountSetupRequirement.md) that the user must do: a page redirects to the page that does it, and a service fails with the [`SetupRequiredCode`](./AccountSetupFilter/SetupRequiredCode.md) error code, whose arguments are the path of that page, which a page handles by going there. The actions with [`AllowDuringAccountSetupAttribute`](./AllowDuringAccountSetupAttribute.md) are allowed. It is checked on each request, so a requirement takes effect at once, and ends when it is done. |
| [OnAuthorization](AccountSetupFilter/OnAuthorization.md)(…) |  |
| const [SetupRequiredCode](AccountSetupFilter/SetupRequiredCode.md) | The error code of a service that is refused until the account is set up. |

## See Also

* **Source:** *[AccountSetupFilter.cs](https://github.com/serenity-is/Serenity/blob/8ad49c747ce6a6ca1e102a2174d789b1205126ed/common-features/src/extensions/Modules/AccountSetup/AccountSetupFilter.cs)*