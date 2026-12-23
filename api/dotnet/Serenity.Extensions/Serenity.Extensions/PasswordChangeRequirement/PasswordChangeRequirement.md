# PasswordChangeRequirement constructor

Requires a user to change the password, e.g. one that an administrator set, before using the application, when the user definition says so (see [`IHasPasswordChangeRequired`](../IHasPasswordChangeRequired.md)) and the user signed in with the password. A user who can't change it here, see [`IPasswordChangePolicy`](../IPasswordChangePolicy.md), isn't asked to.

```csharp
public PasswordChangeRequirement(IUserRetrieveService userRetriever, 
    IEnumerable<IPasswordChangePolicy>? policies = null)
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |
| policies | Tell whether the user can change the password here. |

## See Also

* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* interface [IPasswordChangePolicy](../IPasswordChangePolicy.md)
* class [PasswordChangeRequirement](../PasswordChangeRequirement.md)