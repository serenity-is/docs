# IImpersonationManager interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Decides whether a user can impersonate another one, from its options, the checks that always apply, and the [`IImpersonationPolicy`](./IImpersonationPolicy.md)s. Pro registers one with `AddImpersonation`.

```csharp
public interface IImpersonationManager
```

## Members

| name | description |
| --- | --- |
| [IsEnabled](IImpersonationManager/IsEnabled.md) { get; } | Whether impersonation is turned on, e.g. by the "Impersonation:Enabled" setting. |
| [GetDenial](IImpersonationManager/GetDenial.md)(…) | Gets why the impersonator can't impersonate the target, localized, or null when the impersonator can. |

## See Also

* **Source:** *[IImpersonationManager.cs](https://github.com/serenity-is/Serenity/blob/84daa5b01968b657fa77edf0ab1aa21ae5ddd65d/common-features/src/extensions/Modules/Impersonation/IImpersonationManager.cs)*