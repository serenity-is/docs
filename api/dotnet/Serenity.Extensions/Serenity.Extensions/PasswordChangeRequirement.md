# PasswordChangeRequirement class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Requires a user to change the password, e.g. one that an administrator set, before using the application, when the user definition says so (see [`IHasPasswordChangeRequired`](./IHasPasswordChangeRequired.md)) and the user signed in with the password. A user who can't change it here, see [`IPasswordChangePolicy`](./IPasswordChangePolicy.md), isn't asked to.

```csharp
public class PasswordChangeRequirement : IAccountSetupRequirement
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |
| policies | Tell whether the user can change the password here. |

## Public Members

| name | description |
| --- | --- |
| [PasswordChangeRequirement](PasswordChangeRequirement/PasswordChangeRequirement.md)(…) | Requires a user to change the password, e.g. one that an administrator set, before using the application, when the user definition says so (see [`IHasPasswordChangeRequired`](./IHasPasswordChangeRequired.md)) and the user signed in with the password. A user who can't change it here, see [`IPasswordChangePolicy`](./IPasswordChangePolicy.md), isn't asked to. |
| virtual [Order](PasswordChangeRequirement/Order.md) { get; } |  |
| virtual [SetupUrl](PasswordChangeRequirement/SetupUrl.md) { get; } |  |
| virtual [GetMessage](PasswordChangeRequirement/GetMessage.md)(…) |  |
| virtual [IsRequired](PasswordChangeRequirement/IsRequired.md)(…) |  |

## See Also

* interface [IAccountSetupRequirement](./IAccountSetupRequirement.md)
* **Source:** *[PasswordChangeRequirement.cs](https://github.com/serenity-is/Serenity/blob/5bd9577eaf1e456565b5fad3b1cba2999e4445e0/common-features/src/extensions/Modules/AccountSetup/PasswordChangeRequirement.cs)*