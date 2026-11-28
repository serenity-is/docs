# EmailMessageModel class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

An email that code builds, e.g. an invitation or a two-factor code, which the `EmailMessage` view shows in the layout of the emails, see [`IEmailMessageRenderer`](./IEmailMessageRenderer.md). The texts are plain, and encoded when they are shown.

```csharp
public class EmailMessageModel
```

## Public Members

| name | description |
| --- | --- |
| [EmailMessageModel](EmailMessageModel/EmailMessageModel.md)() | The default constructor. |
| [Button](EmailMessageModel/Button.md) { get; set; } | The button, e.g. the link that accepts an invitation. |
| [Code](EmailMessageModel/Code.md) { get; set; } | A code to show large, e.g. the one of a two-factor authentication. |
| [Greeting](EmailMessageModel/Greeting.md) { get; set; } | The greeting, e.g. "Hello Nancy,". |
| [Notes](EmailMessageModel/Notes.md) { get; set; } | The notes after the message, shown smaller, e.g. until when a link works. |
| [Paragraphs](EmailMessageModel/Paragraphs.md) { get; set; } | The paragraphs of the message. |
| [Subject](EmailMessageModel/Subject.md) { get; set; } | The subject, which is also the title of the email. |

## See Also

* **Source:** *[EmailMessageModel.cs](https://github.com/serenity-is/Serenity/blob/95da51d246831b809a139ae4a17f0dbb007db073/common-features/src/extensions/Modules/EmailSender/EmailMessageModel.cs)*