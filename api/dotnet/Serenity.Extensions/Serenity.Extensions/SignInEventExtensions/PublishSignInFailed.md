# SignInEventExtensions.PublishSignInFailed method (1 of 2)

Publishes that a sign-in with the password failed, for a password validation result that is not valid. Empty usernames are not published.

```csharp
public static void PublishSignInFailed(this IServiceProvider services, string? username, 
    string method, PasswordValidationResult result)
```

| parameter | description |
| --- | --- |
| services | The services, with the publisher. |
| username | The username that was entered. |
| method | How, e.g. [`PasswordMethod`](./PasswordMethod.md). |
| result | The result. |

## See Also

* enum [PasswordValidationResult](../../../Serenity.Net.Core/Serenity.ComponentModel/PasswordValidationResult.md)
* class [SignInEventExtensions](../SignInEventExtensions.md)

---

# SignInEventExtensions.PublishSignInFailed method (2 of 2)

Publishes that a sign-in failed. A username that no user has is not stored.

```csharp
public static void PublishSignInFailed(this IServiceProvider services, string? username, 
    string method, string reason)
```

| parameter | description |
| --- | --- |
| services | The services, with the publisher. |
| username | The username that was entered. |
| method | How, e.g. [`PasswordMethod`](./PasswordMethod.md). |
| reason | Why, see [`SignInFailureReasons`](../SignInFailureReasons.md); [`UnknownUser`](../SignInFailureReasons/UnknownUser.md) when no user has the username. |

## See Also

* class [SignInEventExtensions](../SignInEventExtensions.md)