# InvitationDraft class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

An invitation that someone would send, which the [`IInvitationPolicy`](./IInvitationPolicy.md)s decide about: who is invited, and the roles the user will have when the invitation is accepted.

```csharp
public class InvitationDraft
```

## Public Members

| name | description |
| --- | --- |
| [InvitationDraft](InvitationDraft/InvitationDraft.md)() | The default constructor. |
| [DisplayName](InvitationDraft/DisplayName.md) { get; set; } | The name of the invited person, which the sign-up page fills in. |
| [Email](InvitationDraft/Email.md) { get; set; } | The email address the invitation goes to, which the user signs up with. |
| [RoleIds](InvitationDraft/RoleIds.md) { get; set; } | The IDs of the roles of the application that the user will have, as strings. |

## See Also

* **Source:** *[InvitationDraft.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Invitations/InvitationDraft.cs)*