# EmailSendOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

What is known about a message besides itself, for [`Send`](./IEmailSender/Send.md) and [`Enqueue`](./IEmailQueue/Enqueue.md): how it is sent to several recipients, who they are, what it is about, and how the email queue shows it.

```csharp
public class EmailSendOptions
```

## Public Members

| name | description |
| --- | --- |
| [EmailSendOptions](EmailSendOptions/EmailSendOptions.md)() | The default constructor. |
| [Associations](EmailSendOptions/Associations.md) { get; set; } | The records the message is about. |
| [Culture](EmailSendOptions/Culture.md) { get; set; } | The culture the numbers and dates of the placeholders are formatted in for the recipients without one of their own, or null for the current culture. |
| [DeliveryMode](EmailSendOptions/DeliveryMode.md) { get; set; } | How the message is sent to several recipients. |
| [Failed](EmailSendOptions/Failed.md) { get; set; } | Called with the message and the error of each recipient that a message sent Individually could not be sent to, while others got theirs. When nobody gets it, the error is thrown instead. The email queue, which sends it later, doesn't call it. |
| [Keep](EmailSendOptions/Keep.md) { get; set; } | Whether the email queue keeps the message: the cleanup of the old emails and the purge of its page don't remove it. The settings of the queue can keep the messages of a purpose, whatever this is. A message that is sent directly is not affected. |
| [Personalize](EmailSendOptions/Personalize.md) { get; set; } | Whether the subject and the text parts of the message are templates that are filled for each recipient, e.g. `Dear {{ DisplayName }}`, see [`GetTemplateValues`](./EmailRecipient/GetTemplateValues.md). Only a message sent Individually can be personalized. Text that is not part of the template itself, e.g. the name of a record that was rendered into the body, must not be read as template text, see [`Escape`](./ScribanEmailTemplateRenderer/Escape.md). |
| [Purpose](EmailSendOptions/Purpose.md) { get; set; } | What the message is for, e.g. "PasswordReset" or "Invoice", which the email queue shows and filters by. Unlike [`Template`](./EmailSendOptions/Template.md), it stays the same when the template of the message changes; see [`EmailPurposes`](./EmailPurposes.md) for the ones of the framework. |
| [Recipients](EmailSendOptions/Recipients.md) { get; set; } | The recipients, which replace the ones in the headers of the message when given. |
| [ScheduledDate](EmailSendOptions/ScheduledDate.md) { get; set; } | The UTC time the email queue sends the message at, or null to send it as soon as it can. |
| [Sensitive](EmailSendOptions/Sensitive.md) { get; set; } | Whether the message has something secret in it, e.g. the link of a password reset or a sign-in code, which the email queue doesn't show as it is. |
| [Template](EmailSendOptions/Template.md) { get; set; } | The template the message was rendered from, if any, e.g. the path of a view or the key of an email template, which the email queue shows. |
| [Uid](EmailSendOptions/Uid.md) { get; set; } | The ID of the message, when what sends it may have to send it again without knowing whether it was sent before, e.g. after the server stopped. The email queue doesn't add a message with an ID that it has, and a message that is sent directly has it in its Message-Id, by which many mail servers leave out a second one. |

## See Also

* **Source:** *[EmailSendOptions.cs](https://github.com/serenity-is/Serenity/blob/63784500d99f0bc00d433fdb3379f279dd1d30cf/common-features/src/extensions/Modules/EmailSender/EmailSendOptions.cs)*