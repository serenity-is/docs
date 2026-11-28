# PasswordMyAccountLinkProvider constructor

The link of the my account page to the page that changes the password, or sets one for a user who has none, e.g. one who signs in with an external provider, see IHasPassword.

```csharp
public PasswordMyAccountLinkProvider(IUserRetrieveService userRetriever, ITextLocalizer localizer)
```

| parameter | description |
| --- | --- |
| userRetriever | Gives the user definitions. |
| localizer | The localizer of the texts. |

## See Also

* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [PasswordMyAccountLinkProvider](../PasswordMyAccountLinkProvider.md)