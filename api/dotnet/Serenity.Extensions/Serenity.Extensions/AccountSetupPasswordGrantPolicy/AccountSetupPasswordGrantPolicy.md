# AccountSetupPasswordGrantPolicy constructor

Refuses a token with the password, e.g. the password grant of a token endpoint, to a user who must set something up before using the application, e.g. change a password that an administrator set (see [`IAccountSetupRequirement`](../IAccountSetupRequirement.md)), as a token is used without the pages, so [`AccountSetupFilter`](../AccountSetupFilter.md) can't keep the user to the page that does it. The user signs in with the browser once and does it.

```csharp
public AccountSetupPasswordGrantPolicy(IEnumerable<IAccountSetupRequirement> requirements, 
    IUserClaimCreator claimCreator, ITextLocalizer localizer)
```

| parameter | description |
| --- | --- |
| requirements | The requirements. |
| claimCreator | Creates the principal of a sign-in with the password, to ask the requirements. |
| localizer | The localizer of the message. |

## See Also

* interface [IAccountSetupRequirement](../IAccountSetupRequirement.md)
* interface [IUserClaimCreator](../../../Serenity.Net.Core/Serenity.Abstractions/IUserClaimCreator.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [AccountSetupPasswordGrantPolicy](../AccountSetupPasswordGrantPolicy.md)