# IAccountSessionStore interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Stores the sessions of the users, see [`AccountSession`](./AccountSession.md) and `AddAccountSessions`. The times are in UTC.

```csharp
public interface IAccountSessionStore
```

## Members

| name | description |
| --- | --- |
| [Create](IAccountSessionStore/Create.md)(…) | Adds a session, when a user signs in. |
| [End](IAccountSessionStore/End.md)(…) | Ends a session that lasts, and tells whether it did. |
| [EndAll](IAccountSessionStore/EndAll.md)(…) | Ends the sessions of a user that last, but one, and tells how many it ended. |
| [Get](IAccountSessionStore/Get.md)(…) | Gets a session, ended or not, or null when there is no such session. |
| [ListActive](IAccountSessionStore/ListActive.md)(…) | Lists the sessions of a user that last and were seen lately, the newest first. |
| [Touch](IAccountSessionStore/Touch.md)(…) | Notes that a session is used, with the address of the client. |

## See Also

* **Source:** *[IAccountSessionStore.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/IAccountSessionStore.cs)*