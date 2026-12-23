# PasswordMyAccountLinkProvider constructor

The link of the my account page to the page that changes the password, or sets one for a user who has none, e.g. one who signs in with an external provider, see IHasPassword. It has no address for a user who can't change it here, see [`IPasswordChangePolicy`](../IPasswordChangePolicy.md), only the reason.

```csharp
public PasswordMyAccountLinkProvider(IUserRetrieveService userRetriever, ITextLocalizer localizer, 
    IEnumerable<IPasswordChangePolicy>? policies = null)
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |
| localizer | The localizer of the texts. |
| policies | Tell whether the user can change the password here. |

## See Also

* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* interface [IPasswordChangePolicy](../IPasswordChangePolicy.md)
* class [PasswordMyAccountLinkProvider](../PasswordMyAccountLinkProvider.md)