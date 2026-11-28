# AccountEventEmailModel class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The model of the email that tells a user that the account changed, see [`AccountEventEmailHandler`](./AccountEventEmailHandler.md).

```csharp
public class AccountEventEmailModel
```

## Public Members

| name | description |
| --- | --- |
| [AccountEventEmailModel](AccountEventEmailModel/AccountEventEmailModel.md)() | The default constructor. |
| [Event](AccountEventEmailModel/Event.md) { get; set; } | The event. |
| [Message](AccountEventEmailModel/Message.md) { get; set; } | What changed, as a sentence. |
| [SiteTitle](AccountEventEmailModel/SiteTitle.md) { get; set; } | The name of the site, e.g. for the signature. |
| [Subject](AccountEventEmailModel/Subject.md) { get; set; } | The subject, which is also the title of the email. |

## See Also

* **Source:** *[AccountEventEmailModel.cs](https://github.com/serenity-is/Serenity/blob/66802318169817c46fc50a57aec92c0dfabd2242/common-features/src/extensions/Modules/AccountEvents/AccountEventEmailModel.cs)*