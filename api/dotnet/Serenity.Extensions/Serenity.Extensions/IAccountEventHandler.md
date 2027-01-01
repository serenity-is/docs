# IAccountEventHandler interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Handles the events of the accounts, e.g. emails the user that the password was changed, see [`IAccountEventPublisher`](./IAccountEventPublisher.md). Register one with `services.AddSingleton<IAccountEventHandler, MyHandler>()`, as there can be many. An exception that it throws is logged, and does not undo the change.

```csharp
public interface IAccountEventHandler
```

## Members

| name | description |
| --- | --- |
| [HandleAsync](IAccountEventHandler/HandleAsync.md)(…) | Handles an event. |

## See Also

* **Source:** *[IAccountEventHandler.cs](https://github.com/serenity-is/Serenity/blob/master/common-features/src/extensions/Modules/AccountEvents/IAccountEventHandler.cs)*