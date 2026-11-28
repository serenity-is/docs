# AccountEvent class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Something that happened to an account, e.g. its password was changed, which [`IAccountEventPublisher`](./IAccountEventPublisher.md) tells the [`IAccountEventHandler`](./IAccountEventHandler.md)s of, e.g. one that emails the user. The publisher fills what the code that raises it leaves out: the user from [`UserId`](./AccountEvent/UserId.md), who did it, when, and from where.

```csharp
public class AccountEvent
```

## Public Members

| name | description |
| --- | --- |
| [AccountEvent](AccountEvent/AccountEvent.md)() | The default constructor. |
| [ActorDisplayName](AccountEvent/ActorDisplayName.md) { get; set; } | The display name of the user who did it. |
| [ActorUserId](AccountEvent/ActorUserId.md) { get; set; } | The ID of the user who did it, which is not set when no one was signed in, e.g. for a reset link. |
| [ActorUsername](AccountEvent/ActorUsername.md) { get; set; } | The username of the user who did it. |
| [DisplayName](AccountEvent/DisplayName.md) { get; set; } | The display name of the user. |
| [Email](AccountEvent/Email.md) { get; set; } | The email address of the user. |
| [IPAddress](AccountEvent/IPAddress.md) { get; set; } | The IP address of the request. |
| [IsSelf](AccountEvent/IsSelf.md) { get; } | Whether the user did it, or no one who was signed in, e.g. with a reset link that was emailed to the user. |
| [Kind](AccountEvent/Kind.md) { get; set; } | What happened. |
| [Method](AccountEvent/Method.md) { get; set; } | The key of the two-factor authentication method, e.g. "Email", for the two-factor events, or how the user signed in, e.g. "Password" or "Google", for the sign-in events. |
| [NewValue](AccountEvent/NewValue.md) { get; set; } | The value after, e.g. the new email address of EmailChanged. |
| [OldValue](AccountEvent/OldValue.md) { get; set; } | The value before, e.g. the old email address of EmailChanged. |
| [Reason](AccountEvent/Reason.md) { get; set; } | Why it failed, e.g. "InvalidPassword" of [`SignInFailureReasons`](./SignInFailureReasons.md), for the failed events. |
| [Time](AccountEvent/Time.md) { get; set; } | When it happened, in UTC. |
| [UserAgent](AccountEvent/UserAgent.md) { get; set; } | The user agent of the request, e.g. the browser. |
| [UserId](AccountEvent/UserId.md) { get; set; } | The ID of the user whose account it is. |
| [Username](AccountEvent/Username.md) { get; set; } | The username of the user. |

## See Also

* **Source:** *[AccountEvent.cs](https://github.com/serenity-is/Serenity/blob/c18c0dd0db90ee841b1e4f15f5aa36511f20c061/common-features/src/extensions/Modules/AccountEvents/AccountEvent.cs)*