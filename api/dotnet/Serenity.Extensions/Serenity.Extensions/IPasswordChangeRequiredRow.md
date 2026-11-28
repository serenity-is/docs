# IPasswordChangeRequiredRow interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A user row with a field that tells whether the user must change the password at the next sign-in, which the password pages clear when the user changes or resets the password, see [`AccountPasswordActionsPageBase`](./AccountPasswordActionsPageBase-1.md).

```csharp
public interface IPasswordChangeRequiredRow
```

## Members

| name | description |
| --- | --- |
| [PasswordChangeRequiredField](IPasswordChangeRequiredRow/PasswordChangeRequiredField.md) { get; } | The field. |

## See Also

* **Source:** *[IPasswordChangeRequiredRow.cs](https://github.com/serenity-is/Serenity/blob/8ad49c747ce6a6ca1e102a2174d789b1205126ed/common-features/src/extensions/Modules/AccountSetup/IPasswordChangeRequiredRow.cs)*