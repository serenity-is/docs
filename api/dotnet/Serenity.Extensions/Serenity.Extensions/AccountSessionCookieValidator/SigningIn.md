# AccountSessionCookieValidator.SigningIn method

Notes the time of a sign-in, and starts a session for it, ending the one of the cookie it replaces, if any, and the other sessions of the user when only one is allowed. An impersonator who returns goes on with the own session, and is signed out if it ended meanwhile.

```csharp
public virtual void SigningIn(CookieSigningInContext context)
```

| parameter | description |
| --- | --- |
| context | The context of the sign-in. |

## See Also

* class [AccountSessionCookieValidator](../AccountSessionCookieValidator.md)