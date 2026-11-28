# AccountSetupPasswordGrantPolicy class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Refuses a token with the password, e.g. the password grant of a token endpoint, to a user who must set something up before using the application, e.g. change a password that an administrator set (see [`IAccountSetupRequirement`](./IAccountSetupRequirement.md)), as a token is used without the pages, so [`AccountSetupFilter`](./AccountSetupFilter.md) can't keep the user to the page that does it. The user signs in with the browser once and does it.

```csharp
public class AccountSetupPasswordGrantPolicy : IPasswordGrantPolicy
```

| parameter | description |
| --- | --- |
| requirements | The requirements. |
| claimCreator | Creates the principal of a sign-in with the password, to ask the requirements. |
| localizer | The localizer of the message. |

## Public Members

| name | description |
| --- | --- |
| [AccountSetupPasswordGrantPolicy](AccountSetupPasswordGrantPolicy/AccountSetupPasswordGrantPolicy.md)(…) | Refuses a token with the password, e.g. the password grant of a token endpoint, to a user who must set something up before using the application, e.g. change a password that an administrator set (see [`IAccountSetupRequirement`](./IAccountSetupRequirement.md)), as a token is used without the pages, so [`AccountSetupFilter`](./AccountSetupFilter.md) can't keep the user to the page that does it. The user signs in with the browser once and does it. |
| virtual [GetDenial](AccountSetupPasswordGrantPolicy/GetDenial.md)(…) |  |

## See Also

* interface [IPasswordGrantPolicy](./IPasswordGrantPolicy.md)
* **Source:** *[AccountSetupPasswordGrantPolicy.cs](https://github.com/serenity-is/Serenity/blob/bc55e087b36b831879f7bcdcc119e10a798d0edb/common-features/src/extensions/Modules/AccountSetup/AccountSetupPasswordGrantPolicy.cs)*