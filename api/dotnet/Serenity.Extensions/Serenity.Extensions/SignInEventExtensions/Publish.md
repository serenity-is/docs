# SignInEventExtensions.Publish method

Publishes an event of a user that is found by the username, e.g. one of the other kinds, like Elevated. A username that no user has is not stored.

```csharp
public static void Publish(this IServiceProvider services, AccountEventKind kind, string? username, 
    string? method, string? reason)
```

| parameter | description |
| --- | --- |
| services | The services, with the publisher. |
| kind | What happened. |
| username | The username. |
| method | How, if any. |
| reason | Why it failed, if it did. |

## See Also

* enum [AccountEventKind](../AccountEventKind.md)
* class [SignInEventExtensions](../SignInEventExtensions.md)