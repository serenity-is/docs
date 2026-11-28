# InvitationDecision enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

What an [`IInvitationPolicy`](./IInvitationPolicy.md) decides about an invitation.

```csharp
public enum InvitationDecision
```

## Values

| name | value | description |
| --- | --- | --- |
| Abstain | `0` | The policy has no say, e.g. the inviter is not one it is about. |
| Allow | `1` | The policy allows it, unless another one denies it. |
| Deny | `2` | The policy denies it, whatever the others decide. |

## See Also

* **Source:** *[InvitationDecision.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Invitations/InvitationDecision.cs)*