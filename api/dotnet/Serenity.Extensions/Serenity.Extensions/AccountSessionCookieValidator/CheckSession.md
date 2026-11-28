# AccountSessionCookieValidator.CheckSession method

Checks a session, and notes that it is used, unless it ended or its user is not active.

```csharp
protected virtual bool CheckSession(CookieValidatePrincipalContext context, 
    ClaimsIdentity identity, string sessionId, DateTime now)
```

## Return Value

True when the cookie is fine.

## See Also

* class [AccountSessionCookieValidator](../AccountSessionCookieValidator.md)