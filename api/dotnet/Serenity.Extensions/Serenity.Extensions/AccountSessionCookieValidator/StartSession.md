# AccountSessionCookieValidator.StartSession method

Adds a session for a user to the store, and its ID to the claims of the identity.

```csharp
protected virtual AccountSession StartSession(ClaimsIdentity identity, IUserDefinition user, 
    HttpContext httpContext, DateTime now)
```

## See Also

* class [AccountSession](../AccountSession.md)
* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* class [AccountSessionCookieValidator](../AccountSessionCookieValidator.md)