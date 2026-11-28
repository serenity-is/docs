# AccountSessionCookieValidator.AdoptCookie method

Starts a session for a cookie of before the sessions, so it is tracked from now on without signing in again.

```csharp
protected virtual bool AdoptCookie(CookieValidatePrincipalContext context, ClaimsIdentity identity, 
    DateTime now)
```

## Return Value

True when the cookie is fine, false when its user is not there or not active.

## See Also

* class [AccountSessionCookieValidator](../AccountSessionCookieValidator.md)