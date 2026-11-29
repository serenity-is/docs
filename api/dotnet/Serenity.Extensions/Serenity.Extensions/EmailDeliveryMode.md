# EmailDeliveryMode enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

How a message with several recipients is sent.

```csharp
public enum EmailDeliveryMode
```

## Values

| name | value | description |
| --- | --- | --- |
| Together | `0` | One message to all the recipients, who see each other in the To and Cc headers, as a mail client sends it. |
| Individually | `1` | A message of its own for each recipient, whose To header has only that recipient, e.g. for a bulletin or a notification to many users. Only such a message can be personalized, see [`Personalize`](./EmailSendOptions/Personalize.md). |

## See Also

* **Source:** *[EmailDeliveryMode.cs](https://github.com/serenity-is/Serenity/blob/fa9bd80925bdce1a68ed9dbfef8f7c1b538f1d2c/common-features/src/extensions/Modules/EmailSender/EmailDeliveryMode.cs)*