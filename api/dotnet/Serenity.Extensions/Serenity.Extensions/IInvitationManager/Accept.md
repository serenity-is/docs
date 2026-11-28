# IInvitationManager.Accept method

Accepts the invitation of a link for a user that the application creates with its email address, and gives the roles that the user gets: the policies are asked as the inviter for each role, and the ones the inviter can no longer give are left out. The invitation can be accepted once; it can again if the unit of work rolls back.

```csharp
public InvitationAcceptance Accept(string token, string userId, IUnitOfWork? unitOfWork = null)
```

| parameter | description |
| --- | --- |
| token | The token of the link. |
| userId | The ID of the new user. |
| unitOfWork | The unit of work that creates the user, if any, after which the event is published. |

## Return Value

The invitation, with the roles.

## See Also

* class [InvitationAcceptance](../InvitationAcceptance.md)
* interface [IUnitOfWork](../../../Serenity.Net.Services/Serenity.Data/IUnitOfWork.md)
* interface [IInvitationManager](../IInvitationManager.md)