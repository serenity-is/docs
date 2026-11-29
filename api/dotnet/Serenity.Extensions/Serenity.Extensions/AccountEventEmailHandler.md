# AccountEventEmailHandler class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Emails a user when the account changes, e.g. the password, so the user learns of a change that the user did not do. The email of a changed email address goes to the old address. See [`AccountEventEmailOptions`](./AccountEventEmailOptions.md) to turn it off, or leave some kinds out.

```csharp
public class AccountEventEmailHandler : IAccountEventHandler
```

| parameter | description |
| --- | --- |
| options | The options. |
| localizer | The localizer of the texts. |
| serviceProvider | The services, to render the email when there is no request. |
| emailSender | Sends the emails, without which nothing is sent. |
| httpContextAccessor | Gives the request, whose services render the email. |

## Public Members

| name | description |
| --- | --- |
| [AccountEventEmailHandler](AccountEventEmailHandler/AccountEventEmailHandler.md)(…) | Emails a user when the account changes, e.g. the password, so the user learns of a change that the user did not do. The email of a changed email address goes to the old address. See [`AccountEventEmailOptions`](./AccountEventEmailOptions.md) to turn it off, or leave some kinds out. |
| virtual [HandleAsync](AccountEventEmailHandler/HandleAsync.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| virtual [CreateModel](AccountEventEmailHandler/CreateModel.md)(…) | Creates the model of the email, with its subject and the sentence of what changed. |
| virtual [GetRecipient](AccountEventEmailHandler/GetRecipient.md)(…) | Gets who the email goes to: the old address of a changed email address, else the address of the user. |
| virtual [GetViewName](AccountEventEmailHandler/GetViewName.md)(…) | Gets the view of the email of a kind of event: one of its own when there is one, e.g. `AccountEventEmail.PasswordChanged.cshtml` next to the `AccountEventEmail` view, which an application adds at the same path in its project, else the `AccountEventEmail` view. |
| virtual [IsEmailed](AccountEventEmailHandler/IsEmailed.md)(…) | Whether the user is emailed about this kind of event: the changes of the account, not e.g. the sign-ins. |
| virtual [RenderBody](AccountEventEmailHandler/RenderBody.md)(…) | Renders the body of the email, from the view of its kind, see [`GetViewName`](./AccountEventEmailHandler/GetViewName.md). |

## See Also

* interface [IAccountEventHandler](./IAccountEventHandler.md)
* **Source:** *[AccountEventEmailHandler.cs](https://github.com/serenity-is/Serenity/blob/fa9bd80925bdce1a68ed9dbfef8f7c1b538f1d2c/common-features/src/extensions/Modules/AccountEvents/AccountEventEmailHandler.cs)*