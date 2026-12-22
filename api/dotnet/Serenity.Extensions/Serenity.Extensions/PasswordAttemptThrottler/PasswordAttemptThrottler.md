# PasswordAttemptThrottler constructor

Creates a new instance.

```csharp
public PasswordAttemptThrottler(IMemoryCache cache, string username, IPAddress? address, 
    int clientLimit = 50, int userLimit = 500, TimeSpan? duration = default)
```

| parameter | description |
| --- | --- |
| cache | The memory cache that has the counts. |
| username | The username that the password is tried for, in any casing. |
| address | The address of the client. When it is null, all such attempts are counted as from one client. |
| clientLimit | The limit for the username from the same address. |
| userLimit | The limit for the username from all the addresses. |
| duration | The time that the attempts are counted in, 30 minutes when null. |

## See Also

* class [PasswordAttemptThrottler](../PasswordAttemptThrottler.md)