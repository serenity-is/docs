# AccountEventServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register the events of the accounts.

```csharp
public static class AccountEventServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddAccountEvents](AccountEventServiceCollectionExtensions/AddAccountEvents.md)(…) | Adds [`AccountEventPublisher`](../Serenity.Extensions/AccountEventPublisher.md) as the [`IAccountEventPublisher`](../Serenity.Extensions/IAccountEventPublisher.md), and [`AccountEventEmailHandler`](../Serenity.Extensions/AccountEventEmailHandler.md), which emails the users when their account changes, e.g. the password, with the [`AccountEventEmailOptions`](../Serenity.Extensions/AccountEventEmailOptions.md) that `ConfigureSections` reads. Other handlers can be added as [`IAccountEventHandler`](../Serenity.Extensions/IAccountEventHandler.md)s. |

## See Also

* **Source:** *[AccountEventServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/66802318169817c46fc50a57aec92c0dfabd2242/common-features/src/extensions/Modules/AccountEvents/AccountEventServiceCollectionExtensions.cs)*