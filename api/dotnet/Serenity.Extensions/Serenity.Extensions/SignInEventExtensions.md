# SignInEventExtensions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Publishes the sign-in events of the accounts, see [`IAccountEventPublisher`](./IAccountEventPublisher.md), when the application registers one. A username that no user has is not stored, as it may be a password typed in the wrong box.

```csharp
public static class SignInEventExtensions
```

## Public Members

| name | description |
| --- | --- |
| const [PasswordMethod](SignInEventExtensions/PasswordMethod.md) | The method of the sign-ins with the password on the sign-in page. |
| const [TokenMethod](SignInEventExtensions/TokenMethod.md) | The method of the sign-ins with the password grant of the token endpoint. |
| static [Publish](SignInEventExtensions/Publish.md)(…) | Publishes an event of a user that is found by the username, e.g. one of the other kinds, like Elevated. A username that no user has is not stored. |
| static [PublishSignIn](SignInEventExtensions/PublishSignIn.md)(…) | Publishes that a user signed in. |
| static [PublishSignInFailed](SignInEventExtensions/PublishSignInFailed.md)(…) | Publishes that a sign-in failed. A username that no user has is not stored. (2 methods) |
| static [PublishSignOut](SignInEventExtensions/PublishSignOut.md)(…) | Publishes that a user signed out. |

## See Also

* **Source:** *[SignInEventExtensions.cs](https://github.com/serenity-is/Serenity/blob/c18c0dd0db90ee841b1e4f15f5aa36511f20c061/common-features/src/extensions/Modules/AccountEvents/SignInEventExtensions.cs)*