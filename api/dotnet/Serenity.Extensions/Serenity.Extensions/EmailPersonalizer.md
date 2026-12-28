# EmailPersonalizer class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Makes the messages that are sent for a message with [`EmailSendOptions`](./EmailSendOptions.md): one with the recipients of the options, or one for each recipient, filled with its values when the message is personalized. The templates of the message are parsed once, so a bulletin to many recipients is parsed only once.

```csharp
public class EmailPersonalizer
```

## Public Members

| name | description |
| --- | --- |
| [EmailPersonalizer](EmailPersonalizer/EmailPersonalizer.md)(…) | Creates an instance for a message, which is copied, so it may be changed later. |
| [Personalize](EmailPersonalizer/Personalize.md) { get; } | Whether the subject and the text parts of the message are templates. |
| [Copy](EmailPersonalizer/Copy.md)() | A copy of the message as it is, with its own headers. |
| [CreateFor](EmailPersonalizer/CreateFor.md)(…) | A copy of the message to one recipient, in its To header, with a Message-ID of its own, filled with the values of the recipient when the message is personalized. |
| [CreateForAll](EmailPersonalizer/CreateForAll.md)(…) | A copy of the message to the recipients, in their headers, e.g. for a message sent Together. It is not personalized. |
| static [Expand](EmailPersonalizer/Expand.md)(…) | The messages that are sent for a message with the options: one to all the recipients, or one for each recipient. |
| static [GetRecipients](EmailPersonalizer/GetRecipients.md)(…) | The recipients of a message: the ones of the options when given, or the ones in its To, Cc and Bcc headers. |
| static [Load](EmailPersonalizer/Load.md)(…) | Reads a message that was written before, whatever the length of its headers is. MimeKit refuses one that is longer than 32 KB otherwise, which the recipients of a message to some hundred addresses are. |
| static [SetRecipients](EmailPersonalizer/SetRecipients.md)(…) | Replaces the To, Cc and Bcc headers of a message with the recipients. |
| static [Validate](EmailPersonalizer/Validate.md)(…) | Throws if the options can't be used together, e.g. a personalized message that is not sent Individually, which would send one recipient's values to all. |

## See Also

* **Source:** *[EmailPersonalizer.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/common-features/src/extensions/Modules/EmailSender/EmailPersonalizer.cs)*