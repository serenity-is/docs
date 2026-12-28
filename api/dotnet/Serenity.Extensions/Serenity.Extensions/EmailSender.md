# EmailSender class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Default implementation of [`IEmailSender`](./IEmailSender.md) that sends emails via SMTP, a pickup folder, or an email queue.

```csharp
public class EmailSender : IEmailSender
```

## Public Members

| name | description |
| --- | --- |
| [EmailSender](EmailSender/EmailSender.md)(…) | Default implementation of [`IEmailSender`](./IEmailSender.md) that sends emails via SMTP, a pickup folder, or an email queue. |
| [Send](EmailSender/Send.md)(…) | Sends the specified email message, either directly, via the configured pickup folder, or by enqueuing it when queueing is enabled. (2 methods) |
| static [IsConnectionError](EmailSender/IsConnectionError.md)(…) | Gets whether an error of a send is one of the mail server and not of the email, e.g. as it can't be reached, or refuses the username and password, so that another email would fail too. |

## See Also

* interface [IEmailSender](./IEmailSender.md)
* **Source:** *[EmailSender.cs](https://github.com/serenity-is/Serenity/blob/63784500d99f0bc00d433fdb3379f279dd1d30cf/common-features/src/extensions/Modules/EmailSender/EmailSender.cs)*