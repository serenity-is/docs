# AccountSession class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A session of a user, from a sign-in to its end, which the sign-in cookie refers to by [`SessionId`](./AccountSession/SessionId.md), see [`IAccountSessionStore`](./IAccountSessionStore.md). The times are in UTC.

```csharp
public class AccountSession
```

## Public Members

| name | description |
| --- | --- |
| [AccountSession](AccountSession/AccountSession.md)() | The default constructor. |
| [CreatedDate](AccountSession/CreatedDate.md) { get; set; } | When the user signed in. |
| [EndedDate](AccountSession/EndedDate.md) { get; set; } | When the session ended, or null while it lasts. |
| [EndReason](AccountSession/EndReason.md) { get; set; } | Why the session ended. |
| [ImpersonatorUserId](AccountSession/ImpersonatorUserId.md) { get; set; } | The ID of the user who impersonates the user in this session, if any. |
| [IPAddress](AccountSession/IPAddress.md) { get; set; } | The address of the client when it was last seen. |
| [LastSeenDate](AccountSession/LastSeenDate.md) { get; set; } | When the session was last used, at most a validation interval ago while it is used. |
| [Method](AccountSession/Method.md) { get; set; } | How the user signed in, the authentication type, e.g. "Password" or "Google". |
| [SessionId](AccountSession/SessionId.md) { get; set; } | The ID of the session, a random text that the cookie has as a claim. |
| [UserAgent](AccountSession/UserAgent.md) { get; set; } | The user agent of the client. |
| [UserId](AccountSession/UserId.md) { get; set; } | The ID of the user. |
| [Username](AccountSession/Username.md) { get; set; } | The username of the user when the session began. |

## See Also

* **Source:** *[AccountSession.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/AccountSession.cs)*