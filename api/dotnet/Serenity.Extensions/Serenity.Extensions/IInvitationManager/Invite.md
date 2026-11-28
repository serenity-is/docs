# IInvitationManager.Invite method

Invites someone, as the current user, and emails the link. It throws a validation error when the current user can't, the email address belongs to a user, or has a pending invitation, which can be sent again instead.

```csharp
public Invitation Invite(InvitationDraft invitation)
```

| parameter | description |
| --- | --- |
| invitation | Who is invited, with the roles. |

## Return Value

The invitation.

## See Also

* class [Invitation](../Invitation.md)
* class [InvitationDraft](../InvitationDraft.md)
* interface [IInvitationManager](../IInvitationManager.md)