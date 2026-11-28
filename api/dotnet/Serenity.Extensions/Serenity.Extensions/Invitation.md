# Invitation class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

An invitation to sign up, see [`IInvitationManager`](./IInvitationManager.md). The link of the invitation has a token, which is stored only hashed, so the invitations can't be accepted from the stored ones.

```csharp
public class Invitation
```

## Public Members

| name | description |
| --- | --- |
| [Invitation](Invitation/Invitation.md)() | The default constructor. |
| [AcceptedDate](Invitation/AcceptedDate.md) { get; set; } | When the user signed up with it, in UTC. |
| [AcceptedUserId](Invitation/AcceptedUserId.md) { get; set; } | The ID of the user who signed up with it. |
| [CreatedDate](Invitation/CreatedDate.md) { get; set; } | When it was created, in UTC. |
| [DisplayName](Invitation/DisplayName.md) { get; set; } | The name of the invited person, which the sign-up page fills in. |
| [Email](Invitation/Email.md) { get; set; } | The email address the invitation went to, which the user signs up with. |
| [ExpiresDate](Invitation/ExpiresDate.md) { get; set; } | When the link of the last sending expires, in UTC. |
| [InvitationId](Invitation/InvitationId.md) { get; set; } | The ID of the invitation. |
| [InvitedByDisplayName](Invitation/InvitedByDisplayName.md) { get; set; } | The display name of the user who invited, when it invited. |
| [InvitedByUserId](Invitation/InvitedByUserId.md) { get; set; } | The ID of the user who invited. |
| [InvitedByUsername](Invitation/InvitedByUsername.md) { get; set; } | The username of the user who invited, when it invited. |
| [RevokedDate](Invitation/RevokedDate.md) { get; set; } | When it was revoked, in UTC. |
| [RoleIds](Invitation/RoleIds.md) { get; set; } | The IDs of the roles of the application that the user will have, as strings. |
| [SentDate](Invitation/SentDate.md) { get; set; } | When it was last sent, in UTC: a resend sends a new link, and the old one no longer works. |
| [GetStatus](Invitation/GetStatus.md)(…) | Gets the state of the invitation at a time. |

## See Also

* **Source:** *[Invitation.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Invitations/Invitation.cs)*