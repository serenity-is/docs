# AccountSessionOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Options of the sessions of the users, see `AddAccountSessions`.

```csharp
public class AccountSessionOptions
```

## Public Members

| name | description |
| --- | --- |
| [AccountSessionOptions](AccountSessionOptions/AccountSessionOptions.md)() | The default constructor. |
| [Concurrent](AccountSessionOptions/Concurrent.md) { get; set; } | Whether a user can have more than one session at a time. Allow by default. |
| [Enabled](AccountSessionOptions/Enabled.md) { get; set; } | Whether the sessions are tracked and checked. True by default. |
| [IdleMinutes](AccountSessionOptions/IdleMinutes.md) { get; set; } | The minutes after which a session that was not used is no longer listed as active. The expiration of the sign-in cookie when not set, as its cookie is expired then. |
| [RetentionDays](AccountSessionOptions/RetentionDays.md) { get; set; } | The number of days the sessions that ended are kept. Zero keeps them forever. 90 by default. |
| [ValidationMinutes](AccountSessionOptions/ValidationMinutes.md) { get; set; } | How often, in minutes, the session of a sign-in cookie is checked, so a session that is signed out elsewhere, or a user who is deactivated, is signed out within this time. 1 by default. |
| const [SectionKey](AccountSessionOptions/SectionKey.md) | The configuration section key of the session options. |

## See Also

* **Source:** *[AccountSessionOptions.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/AccountSessionOptions.cs)*