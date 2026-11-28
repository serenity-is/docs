# InvitationAcceptance class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The result of accepting an invitation, see [`Accept`](./IInvitationManager/Accept.md): the roles that the application gives the new user, and the ones that were left out, as the inviter can no longer give them.

```csharp
public class InvitationAcceptance
```

## Public Members

| name | description |
| --- | --- |
| [InvitationAcceptance](InvitationAcceptance/InvitationAcceptance.md)() | The default constructor. |
| [DroppedRoleIds](InvitationAcceptance/DroppedRoleIds.md) { get; set; } | The IDs of the roles of the invitation that the inviter can no longer give, which the user doesn't get. |
| [Invitation](InvitationAcceptance/Invitation.md) { get; set; } | The invitation, which is accepted now. |
| [RoleIds](InvitationAcceptance/RoleIds.md) { get; set; } | The IDs of the roles that the new user gets. |

## See Also

* **Source:** *[InvitationAcceptance.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Invitations/InvitationAcceptance.cs)*