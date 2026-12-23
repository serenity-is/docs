# AccountSessionClaimTypes class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The claims of the sessions of the users, see `AddAccountSessions`.

```csharp
public static class AccountSessionClaimTypes
```

## Public Members

| name | description |
| --- | --- |
| const [SessionId](AccountSessionClaimTypes/SessionId.md) | The claim of a sign-in cookie with the ID of its session. |
| const [SignInTime](AccountSessionClaimTypes/SignInTime.md) | The claim of a sign-in cookie with the time the user signed in, as UTC ticks. Unlike the time that the cookie was issued, it stays the same when the cookie is renewed, or the user returns from an impersonation. |
| static [GetSessionId](AccountSessionClaimTypes/GetSessionId.md)(…) | Gets the ID of the session of a signed-in user, or null. |
| static [GetSignInTime](AccountSessionClaimTypes/GetSignInTime.md)(…) | Gets the time that a signed-in user signed in, or null when it is not known, e.g. for a cookie of an earlier version. |

## See Also

* **Source:** *[AccountSessionClaimTypes.cs](https://github.com/serenity-is/Serenity/blob/e4a7b6a601ab3f63374eff105c66d8841e7371fa/common-features/src/extensions/Modules/AccountSessions/AccountSessionClaimTypes.cs)*