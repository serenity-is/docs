# AccountSessionServiceCollectionExtensions.AddSignInCookieValidation method

Signs out the sign-in cookies of the default cookie scheme whose user is deactivated, deleted, or has another username now, as a cookie works by itself otherwise until it expires. [`AddAccountSessions`](./AddAccountSessions.md) includes it.

```csharp
public static IServiceCollection AddSignInCookieValidation(this IServiceCollection collection)
```

| parameter | description |
| --- | --- |
| collection | The services. |

## See Also

* class [AccountSessionServiceCollectionExtensions](../AccountSessionServiceCollectionExtensions.md)