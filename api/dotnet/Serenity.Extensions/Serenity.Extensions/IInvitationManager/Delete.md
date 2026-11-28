# IInvitationManager.Delete method

Deletes invitations that are no longer pending: accepted, revoked or expired. A pending one is revoked first.

```csharp
public int Delete(IEnumerable<long> invitationIds)
```

| parameter | description |
| --- | --- |
| invitationIds | The IDs of the invitations. |

## Return Value

The number of the invitations that were deleted.

## See Also

* interface [IInvitationManager](../IInvitationManager.md)