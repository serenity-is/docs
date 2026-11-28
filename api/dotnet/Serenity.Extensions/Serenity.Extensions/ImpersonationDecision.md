# ImpersonationDecision enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

What an [`IImpersonationPolicy`](./IImpersonationPolicy.md) says about a user impersonating another one.

```csharp
public enum ImpersonationDecision
```

## Values

| name | value | description |
| --- | --- | --- |
| Abstain | `0` | The policy has no say, e.g. the impersonator doesn't have its permission. |
| Allow | `1` | The policy allows it, unless another one denies it. |
| Deny | `2` | The policy denies it, whatever the others say. |

## See Also

* **Source:** *[ImpersonationDecision.cs](https://github.com/serenity-is/Serenity/blob/84daa5b01968b657fa77edf0ab1aa21ae5ddd65d/common-features/src/extensions/Modules/Impersonation/ImpersonationDecision.cs)*