# PasswordAttemptThrottler class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Limits the wrong passwords that are tried for a username, mainly for each client address, so someone who tries many of them doesn't lock the user out at the other addresses. A higher limit for the username, whatever the address is, slows down the ones who have many addresses.

```csharp
public class PasswordAttemptThrottler
```

## Public Members

| name | description |
| --- | --- |
| [PasswordAttemptThrottler](PasswordAttemptThrottler/PasswordAttemptThrottler.md)(…) | Creates a new instance. |
| [Check](PasswordAttemptThrottler/Check.md)() | Counts an attempt, which must be done before the password is checked. |
| [Reset](PasswordAttemptThrottler/Reset.md)() | Clears the counts of the username, for this address and for all of them together, after a right password. |
| const [DefaultClientLimit](PasswordAttemptThrottler/DefaultClientLimit.md) | The default limit for a username from the same address. |
| const [DefaultUserLimit](PasswordAttemptThrottler/DefaultUserLimit.md) | The default limit for a username from all the addresses. |

## See Also

* **Source:** *[PasswordAttemptThrottler.cs](https://github.com/serenity-is/Serenity/blob/edef8e372564c6578d4835aa10246cb6a466e947/common-features/src/extensions/Modules/RateLimiting/PasswordAttemptThrottler.cs)*