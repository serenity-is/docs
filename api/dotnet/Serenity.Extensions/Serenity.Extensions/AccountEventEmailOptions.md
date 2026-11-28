# AccountEventEmailOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Options of [`AccountEventEmailHandler`](./AccountEventEmailHandler.md), which emails the users when their account changes, read from the "AccountEventEmails" section of the settings.

```csharp
public class AccountEventEmailOptions
```

## Public Members

| name | description |
| --- | --- |
| [AccountEventEmailOptions](AccountEventEmailOptions/AccountEventEmailOptions.md)() | The default constructor. |
| [Enabled](AccountEventEmailOptions/Enabled.md) { get; set; } | Whether the users are emailed. Default is true. |
| [Skip](AccountEventEmailOptions/Skip.md) { get; set; } | The kinds of the events that are not emailed, e.g. "UsernameChanged, TwoFactorEnabled", separated by commas, semicolons or white space (see [`SettingsList`](./SettingsList.md)), and compared ignoring case. |
| [IsEnabledFor](AccountEventEmailOptions/IsEnabledFor.md)(…) | Checks whether the events of a kind are emailed. |
| const [SectionKey](AccountEventEmailOptions/SectionKey.md) | The default section key in appsettings.json |

## See Also

* **Source:** *[AccountEventEmailOptions.cs](https://github.com/serenity-is/Serenity/blob/66802318169817c46fc50a57aec92c0dfabd2242/common-features/src/extensions/Modules/AccountEvents/AccountEventEmailOptions.cs)*