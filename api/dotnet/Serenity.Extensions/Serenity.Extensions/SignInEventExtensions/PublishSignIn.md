# SignInEventExtensions.PublishSignIn method

Publishes that a user signed in.

```csharp
public static void PublishSignIn(this IServiceProvider services, string username, string method)
```

| parameter | description |
| --- | --- |
| services | The services, with the publisher. |
| username | The username. |
| method | How, e.g. [`PasswordMethod`](./PasswordMethod.md), or the name of an external provider. |

## See Also

* class [SignInEventExtensions](../SignInEventExtensions.md)