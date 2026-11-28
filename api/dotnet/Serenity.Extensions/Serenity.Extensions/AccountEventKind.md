# AccountEventKind enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

What happened to an account, see [`AccountEvent`](./AccountEvent.md).

```csharp
public enum AccountEventKind
```

## Values

| name | value | description |
| --- | --- | --- |
| PasswordChanged | `1` | The password was changed, by the user, an administrator, or a reset link. |
| EmailChanged | `2` | The email address was changed, from [`OldValue`](./AccountEvent/OldValue.md) to [`NewValue`](./AccountEvent/NewValue.md). |
| UsernameChanged | `3` | The username was changed, from [`OldValue`](./AccountEvent/OldValue.md) to [`NewValue`](./AccountEvent/NewValue.md). |
| TwoFactorEnabled | `4` | A two-factor authentication method was set up, see [`Method`](./AccountEvent/Method.md). |
| TwoFactorDisabled | `5` | A two-factor authentication method was removed, see [`Method`](./AccountEvent/Method.md). |
| TwoFactorReset | `6` | All the two-factor authentication methods were removed by an administrator, e.g. for a lost device. |
| SignedIn | `20` | The user signed in, with [`Method`](./AccountEvent/Method.md), e.g. "Password", "Google", or "Token" for the password grant of the token endpoint. |
| SignInFailed | `21` | A sign-in failed, for [`Reason`](./AccountEvent/Reason.md), see [`SignInFailureReasons`](./SignInFailureReasons.md). Without a user when the username is not known, which is not stored, as it may be a password typed in the wrong box. |
| SignedOut | `22` | The user signed out. |
| Elevated | `23` | The user confirmed the password for the sensitive actions, see [`IElevationHandler`](../Serenity.Abstractions/IElevationHandler.md). |
| ElevationFailed | `24` | The user entered a wrong password to confirm a sensitive action. |
| PasswordResetRequested | `25` | A link to reset the password was emailed to the user. |
| SessionsRevoked | `26` | Sessions of the user were signed out, why in [`Reason`](./AccountEvent/Reason.md) (an [`AccountSessionEndReason`](./AccountSessionEndReason.md)), and how many in [`NewValue`](./AccountEvent/NewValue.md). |
| ImpersonationStarted | `27` | Someone began to impersonate the user, who is in [`ActorUserId`](./AccountEvent/ActorUserId.md). |
| ImpersonationEnded | `28` | An impersonation of the user ended, by its impersonator, or for [`Reason`](./AccountEvent/Reason.md), e.g. its time was up. |
| InvitationSent | `29` | Someone was invited to sign up, to the email address in [`NewValue`](./AccountEvent/NewValue.md) (and [`Email`](./AccountEvent/Email.md)), by [`ActorUserId`](./AccountEvent/ActorUserId.md); there is no user yet. A resend is one too. |
| InvitationAccepted | `30` | The user signed up with an invitation, of the user in [`NewValue`](./AccountEvent/NewValue.md); the [`Reason`](./AccountEvent/Reason.md) is "RolesDropped" when the inviter could no longer give some of its roles. |
| InvitationRevoked | `31` | An invitation to the email address in [`NewValue`](./AccountEvent/NewValue.md) was revoked, by [`ActorUserId`](./AccountEvent/ActorUserId.md). |

## See Also

* **Source:** *[AccountEventKind.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/AccountEvents/AccountEventKind.cs)*