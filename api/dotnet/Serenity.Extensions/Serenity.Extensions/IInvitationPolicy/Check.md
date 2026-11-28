# IInvitationPolicy.Check method

Decides whether the inviter, the current user, can send the invitation.

```csharp
public InvitationDecision Check(ClaimsPrincipal inviter, InvitationDraft invitation, 
    out string? reason)
```

| parameter | description |
| --- | --- |
| inviter | The user who invites, who is the current user. |
| invitation | The invitation, with the roles. |
| reason | Why, for a denial, localized. |

## See Also

* enum [InvitationDecision](../InvitationDecision.md)
* class [InvitationDraft](../InvitationDraft.md)
* interface [IInvitationPolicy](../IInvitationPolicy.md)