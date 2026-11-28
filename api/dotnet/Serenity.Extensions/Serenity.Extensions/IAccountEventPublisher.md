# IAccountEventPublisher interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Tells the [`IAccountEventHandler`](./IAccountEventHandler.md)s of something that happened to an account, e.g. the password was changed.

```csharp
public interface IAccountEventPublisher
```

## Members

| name | description |
| --- | --- |
| [Publish](IAccountEventPublisher/Publish.md)(…) | Fills what the event leaves out, i.e. the user from its ID, who did it, when, and from where, and tells the handlers, when the unit of work is committed if one is given, so a change that is rolled back is not told. |

## See Also

* **Source:** *[IAccountEventPublisher.cs](https://github.com/serenity-is/Serenity/blob/66802318169817c46fc50a57aec92c0dfabd2242/common-features/src/extensions/Modules/AccountEvents/IAccountEventPublisher.cs)*