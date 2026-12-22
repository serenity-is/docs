# AccountSessionEndReason enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Why a session of a user ended, see [`EndReason`](./AccountSession/EndReason.md).

```csharp
public enum AccountSessionEndReason
```

## Values

| name | value | description |
| --- | --- | --- |
| SignedOut | `1` | The user signed out. |
| RevokedByUser | `2` | The user signed it out from another session, e.g. on the my account page. |
| RevokedByAdmin | `3` | An administrator signed the user out everywhere. |
| PasswordChanged | `4` | The password of the user changed. |
| TwoFactorReset | `5` | An administrator reset the two-factor authentication of the user. |
| Deactivated | `6` | The user was deactivated, or no longer exists. |
| Replaced | `7` | The user signed in again, and only one session is allowed, see [`AccountSessionConcurrency`](./AccountSessionConcurrency.md). |
| UsernameChanged | `8` | The username of the user changed, which the cookies have. |

## See Also

* **Source:** *[AccountSessionEndReason.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/AccountSessions/AccountSessionEndReason.cs)*