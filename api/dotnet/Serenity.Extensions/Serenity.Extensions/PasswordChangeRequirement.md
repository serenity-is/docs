# PasswordChangeRequirement class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Requires a user to change the password, e.g. one that an administrator set, before using the application, when the user definition says so (see [`IHasPasswordChangeRequired`](./IHasPasswordChangeRequired.md)) and the user signed in with the password.

```csharp
public class PasswordChangeRequirement : IAccountSetupRequirement
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |

## Public Members

| name | description |
| --- | --- |
| [PasswordChangeRequirement](PasswordChangeRequirement/PasswordChangeRequirement.md)(…) | Requires a user to change the password, e.g. one that an administrator set, before using the application, when the user definition says so (see [`IHasPasswordChangeRequired`](./IHasPasswordChangeRequired.md)) and the user signed in with the password. |
| virtual [Order](PasswordChangeRequirement/Order.md) { get; } |  |
| virtual [SetupUrl](PasswordChangeRequirement/SetupUrl.md) { get; } |  |
| virtual [GetMessage](PasswordChangeRequirement/GetMessage.md)(…) |  |
| virtual [IsRequired](PasswordChangeRequirement/IsRequired.md)(…) |  |

## See Also

* interface [IAccountSetupRequirement](./IAccountSetupRequirement.md)
* **Source:** *[PasswordChangeRequirement.cs](https://github.com/serenity-is/Serenity/blob/8ad49c747ce6a6ca1e102a2174d789b1205126ed/common-features/src/extensions/Modules/AccountSetup/PasswordChangeRequirement.cs)*