# IHasPasswordChangeRequired interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A user definition that tells whether the user must change the password at the next sign-in, e.g. after an administrator set it, see [`PasswordChangeRequirement`](./PasswordChangeRequirement.md).

```csharp
public interface IHasPasswordChangeRequired
```

## Members

| name | description |
| --- | --- |
| [PasswordChangeRequired](IHasPasswordChangeRequired/PasswordChangeRequired.md) { get; } | Whether the user must change the password. |

## See Also

* **Source:** *[IHasPasswordChangeRequired.cs](https://github.com/serenity-is/Serenity/blob/8ad49c747ce6a6ca1e102a2174d789b1205126ed/common-features/src/extensions/Modules/AccountSetup/IHasPasswordChangeRequired.cs)*