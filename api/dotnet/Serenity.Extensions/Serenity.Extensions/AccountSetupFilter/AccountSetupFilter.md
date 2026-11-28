# AccountSetupFilter constructor

Keeps a signed in user who must still set up the account, e.g. change a password that an administrator set, from the application until it is done, by the first [`IAccountSetupRequirement`](../IAccountSetupRequirement.md) that the user must do: a page redirects to the page that does it, and a service fails with the [`SetupRequiredCode`](./SetupRequiredCode.md) error code, whose arguments are the path of that page, which a page handles by going there. The actions with [`AllowDuringAccountSetupAttribute`](../AllowDuringAccountSetupAttribute.md) are allowed. It is checked on each request, so a requirement takes effect at once, and ends when it is done.

```csharp
public AccountSetupFilter(IEnumerable<IAccountSetupRequirement> requirements, 
    ITextLocalizer localizer)
```

| parameter | description |
| --- | --- |
| requirements | The requirements. |
| localizer | The localizer of the messages. |

## See Also

* interface [IAccountSetupRequirement](../IAccountSetupRequirement.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [AccountSetupFilter](../AccountSetupFilter.md)