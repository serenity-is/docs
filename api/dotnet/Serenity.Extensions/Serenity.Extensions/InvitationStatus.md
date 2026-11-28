# InvitationStatus enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The state of an [`Invitation`](./Invitation.md).

```csharp
public enum InvitationStatus
```

## Values

| name | value | description |
| --- | --- | --- |
| Pending | `1` | It was sent, and can be accepted until it expires. |
| Accepted | `2` | The user signed up with it. |
| Revoked | `3` | It was revoked before it was accepted. |
| Expired | `4` | It was not accepted in time. |

## See Also

* **Source:** *[InvitationStatus.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Invitations/InvitationStatus.cs)*