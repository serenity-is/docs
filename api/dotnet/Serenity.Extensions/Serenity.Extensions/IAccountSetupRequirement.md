# IAccountSetupRequirement interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Something that a signed in user must do before using the application, e.g. change a password that an administrator set, or set up two-factor authentication. [`AccountSetupFilter`](./AccountSetupFilter.md) keeps the user to the page that does it, until it is done. Register one with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IAccountSetupRequirement, MyRequirement>())`.

```csharp
public interface IAccountSetupRequirement
```

## Members

| name | description |
| --- | --- |
| [Order](IAccountSetupRequirement/Order.md) { get; } | The order of the requirement among the others, the first that a user must do is asked first, e.g. a password change (10) before the setup of two-factor authentication (20). |
| [SetupUrl](IAccountSetupRequirement/SetupUrl.md) { get; } | The page where the user does it, e.g. "~/Account/ChangePassword". |
| [GetMessage](IAccountSetupRequirement/GetMessage.md)(…) | The message of a service that is refused until it is done. |
| [IsRequired](IAccountSetupRequirement/IsRequired.md)(…) | Whether the user must do it now. It is called on each request of a signed in user, so it should be fast, e.g. use the cached user definition. |

## See Also

* **Source:** *[IAccountSetupRequirement.cs](https://github.com/serenity-is/Serenity/blob/8ad49c747ce6a6ca1e102a2174d789b1205126ed/common-features/src/extensions/Modules/AccountSetup/IAccountSetupRequirement.cs)*