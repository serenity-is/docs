# SignInFailureReasons class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Why a sign-in failed, the [`Reason`](./AccountEvent/Reason.md) of SignInFailed.

```csharp
public static class SignInFailureReasons
```

## Public Members

| name | description |
| --- | --- |
| const [Denied](SignInFailureReasons/Denied.md) | A sign-in policy refused it, e.g. a user who signs in with an external provider, see [`IPasswordSignInPolicy`](./IPasswordSignInPolicy.md) and [`IPasswordGrantPolicy`](./IPasswordGrantPolicy.md). |
| const [InactiveUser](SignInFailureReasons/InactiveUser.md) | The user is not active. |
| const [InvalidPassword](SignInFailureReasons/InvalidPassword.md) | The password is wrong. |
| const [Other](SignInFailureReasons/Other.md) | Something else, e.g. the directory could not be reached. |
| const [Throttled](SignInFailureReasons/Throttled.md) | Too many attempts were made lately. |
| const [TwoFactorFailed](SignInFailureReasons/TwoFactorFailed.md) | The two-factor authentication code is wrong or expired. |
| const [UnknownUser](SignInFailureReasons/UnknownUser.md) | No user has the username, which is not stored. |
| static [From](SignInFailureReasons/From.md)(…) | Gets the reason of a password validation result that is not valid. |

## See Also

* **Source:** *[SignInFailureReasons.cs](https://github.com/serenity-is/Serenity/blob/c18c0dd0db90ee841b1e4f15f5aa36511f20c061/common-features/src/extensions/Modules/AccountEvents/SignInFailureReasons.cs)*