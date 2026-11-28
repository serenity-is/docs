# IInvitationManager.GetDenial method

Gets why the inviter can't send an invitation, localized, or null when the inviter can.

```csharp
public string? GetDenial(ClaimsPrincipal inviter, InvitationDraft invitation)
```

| parameter | description |
| --- | --- |
| inviter | The user who would invite, who is the current user. |
| invitation | The invitation, with the roles. |

## See Also

* class [InvitationDraft](../InvitationDraft.md)
* interface [IInvitationManager](../IInvitationManager.md)