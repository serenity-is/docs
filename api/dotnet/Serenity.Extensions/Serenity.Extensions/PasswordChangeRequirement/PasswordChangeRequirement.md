# PasswordChangeRequirement constructor

Requires a user to change the password, e.g. one that an administrator set, before using the application, when the user definition says so (see [`IHasPasswordChangeRequired`](../IHasPasswordChangeRequired.md)) and the user signed in with the password.

```csharp
public PasswordChangeRequirement(IUserRetrieveService userRetriever)
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |

## See Also

* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* class [PasswordChangeRequirement](../PasswordChangeRequirement.md)