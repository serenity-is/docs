# IInvitationManager interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Sends the invitations to sign up, and accepts them, see [`Invitation`](./Invitation.md). Who can invite whom, with which roles, is decided by the [`IInvitationPolicy`](./IInvitationPolicy.md)s. The application creates the user when an invitation is accepted, on its sign-up page, and gives the user the roles of [`Accept`](./IInvitationManager/Accept.md). Pro registers one with `AddInvitations`.

```csharp
public interface IInvitationManager
```

## Members

| name | description |
| --- | --- |
| [IsEnabled](IInvitationManager/IsEnabled.md) { get; } | Whether the invitations are turned on, e.g. by the "Invitations:Enabled" setting. |
| [Accept](IInvitationManager/Accept.md)(…) | Accepts the invitation of a link for a user that the application creates with its email address, and gives the roles that the user gets: the policies are asked as the inviter for each role, and the ones the inviter can no longer give are left out. The invitation can be accepted once; it can again if the unit of work rolls back. |
| [Delete](IInvitationManager/Delete.md)(…) | Deletes invitations that are no longer pending: accepted, revoked or expired. A pending one is revoked first. |
| [FindPending](IInvitationManager/FindPending.md)(…) | Gets the invitation of a link, or null when it is not one that can be accepted, e.g. expired or used. |
| [GetDenial](IInvitationManager/GetDenial.md)(…) | Gets why the inviter can't send an invitation, localized, or null when the inviter can. |
| [Invite](IInvitationManager/Invite.md)(…) | Invites someone, as the current user, and emails the link. It throws a validation error when the current user can't, the email address belongs to a user, or has a pending invitation, which can be sent again instead. |
| [Resend](IInvitationManager/Resend.md)(…) | Sends a pending, or an expired, invitation again, with a new link, so the old one no longer works. |
| [Revoke](IInvitationManager/Revoke.md)(…) | Revokes a pending invitation, so its link no longer works. |

## See Also

* **Source:** *[IInvitationManager.cs](https://github.com/serenity-is/Serenity/blob/7272a468eeaf84003dd3eb668a037431bbfc1ac0/common-features/src/extensions/Modules/Invitations/IInvitationManager.cs)*