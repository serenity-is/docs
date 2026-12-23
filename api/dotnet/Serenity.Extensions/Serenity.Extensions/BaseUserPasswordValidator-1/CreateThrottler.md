# BaseUserPasswordValidator&lt;TUserRow&gt;.CreateThrottler method

Creates the throttler that limits the wrong passwords. By default, there can be 50 in 30 minutes for a user from the same address, and 500 from all of them.

```csharp
protected virtual PasswordAttemptThrottler CreateThrottler(string username)
```

| parameter | description |
| --- | --- |
| username | The username |

## See Also

* class [PasswordAttemptThrottler](../PasswordAttemptThrottler.md)
* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)