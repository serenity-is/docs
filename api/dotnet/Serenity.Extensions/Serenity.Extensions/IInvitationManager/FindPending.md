# IInvitationManager.FindPending method

Gets the invitation of a link, or null when it is not one that can be accepted, e.g. expired or used.

```csharp
public Invitation? FindPending(string token)
```

| parameter | description |
| --- | --- |
| token | The token of the link. |

## See Also

* class [Invitation](../Invitation.md)
* interface [IInvitationManager](../IInvitationManager.md)