# AccountEventServiceCollectionExtensions.AddAccountEvents method

Adds [`AccountEventPublisher`](../../Serenity.Extensions/AccountEventPublisher.md) as the [`IAccountEventPublisher`](../../Serenity.Extensions/IAccountEventPublisher.md), and [`AccountEventEmailHandler`](../../Serenity.Extensions/AccountEventEmailHandler.md), which emails the users when their account changes, e.g. the password, with the [`AccountEventEmailOptions`](../../Serenity.Extensions/AccountEventEmailOptions.md) that `ConfigureSections` reads. Other handlers can be added as [`IAccountEventHandler`](../../Serenity.Extensions/IAccountEventHandler.md)s.

```csharp
public static IServiceCollection AddAccountEvents(this IServiceCollection collection)
```

| parameter | description |
| --- | --- |
| collection | The service collection. |

## Remarks

The "AccountEventEmails" section of the settings has the options of the emails.

## See Also

* class [AccountEventServiceCollectionExtensions](../AccountEventServiceCollectionExtensions.md)