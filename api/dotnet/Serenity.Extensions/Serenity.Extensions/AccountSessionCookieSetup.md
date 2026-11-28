# AccountSessionCookieSetup class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Calls the [`AccountSessionCookieValidator`](./AccountSessionCookieValidator.md) from the events of the default cookie scheme, after the handlers that the application set, if any, so the sessions work without a change in the code that signs the users in. An application that gives its events as a type (`EventsType`) calls the validator from them instead.

```csharp
public class AccountSessionCookieSetup : IPostConfigureOptions<CookieAuthenticationOptions>
```

## Public Members

| name | description |
| --- | --- |
| [AccountSessionCookieSetup](AccountSessionCookieSetup/AccountSessionCookieSetup.md)() | The default constructor. |
| [PostConfigure](AccountSessionCookieSetup/PostConfigure.md)(…) |  |

## See Also

* **Source:** *[AccountSessionCookieSetup.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/AccountSessionCookieSetup.cs)*