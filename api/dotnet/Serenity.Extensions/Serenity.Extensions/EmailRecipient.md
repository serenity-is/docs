# EmailRecipient record
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A recipient of a message, with what is known about it besides its address: the user it is, which the email queue keeps to list the emails of a user, and the values the placeholders of a personalized message are filled with, e.g. `Dear {{ DisplayName }}` or `{{ Branch }}`.

```csharp
public record EmailRecipient
```

## Public Members

| name | description |
| --- | --- |
| [EmailRecipient](EmailRecipient/EmailRecipient.md)(…) | A recipient of a message, with what is known about it besides its address: the user it is, which the email queue keeps to list the emails of a user, and the values the placeholders of a personalized message are filled with, e.g. `Dear {{ DisplayName }}` or `{{ Branch }}`. |
| [Address](EmailRecipient/Address.md) { get; set; } | The email address. |
| [Culture](EmailRecipient/Culture.md) { get; set; } | The culture the numbers and dates of the placeholders are formatted in, e.g. "de-DE", or null for the one of [`Culture`](./EmailSendOptions/Culture.md). |
| [DisplayName](EmailRecipient/DisplayName.md) { get; set; } | The name shown next to the address, and the value of the `DisplayName` placeholder. |
| [Kind](EmailRecipient/Kind.md) { get; set; } | The header the recipient is in. |
| [UserId](EmailRecipient/UserId.md) { get; set; } | The ID of the user the recipient is, if it is one. |
| [Username](EmailRecipient/Username.md) { get; set; } | The username of the user the recipient is, if it is one. |
| [Values](EmailRecipient/Values.md) { get; set; } | Other values for the placeholders of a personalized message, e.g. "Branch". The properties of the recipient (`Address`, `DisplayName`, `Username`, `UserId`) win over a value of the same name. |
| virtual [GetTemplateValues](EmailRecipient/GetTemplateValues.md)() | The values the placeholders of a personalized message are filled with for this recipient. |

## See Also

* **Source:** *[EmailRecipient.cs](https://github.com/serenity-is/Serenity/blob/fa9bd80925bdce1a68ed9dbfef8f7c1b538f1d2c/common-features/src/extensions/Modules/EmailSender/EmailRecipient.cs)*