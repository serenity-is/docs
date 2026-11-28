# AccountEventEmailHandler constructor

Emails a user when the account changes, e.g. the password, so the user learns of a change that the user did not do. The email of a changed email address goes to the old address. See [`AccountEventEmailOptions`](../AccountEventEmailOptions.md) to turn it off, or leave some kinds out.

```csharp
public AccountEventEmailHandler(IOptions<AccountEventEmailOptions> options, 
    ITextLocalizer localizer, IServiceProvider serviceProvider, IEmailSender? emailSender = null, 
    IHttpContextAccessor? httpContextAccessor = null)
```

| parameter | description |
| --- | --- |
| options | The options. |
| localizer | The localizer of the texts. |
| serviceProvider | The services, to render the email when there is no request. |
| emailSender | Sends the emails, without which nothing is sent. |
| httpContextAccessor | Gives the request, whose services render the email. |

## See Also

* class [AccountEventEmailOptions](../AccountEventEmailOptions.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* interface [IEmailSender](../IEmailSender.md)
* class [AccountEventEmailHandler](../AccountEventEmailHandler.md)