# AccountSessionCookieValidator.ValidatePrincipalAsync method

Checks the session of a cookie, when it was not checked lately, and signs it out when the session ended or its user is not active, else notes that it is used and renews the cookie with the time it was checked.

```csharp
public virtual Task ValidatePrincipalAsync(CookieValidatePrincipalContext context)
```

| parameter | description |
| --- | --- |
| context | The context of the check. |

## See Also

* class [AccountSessionCookieValidator](../AccountSessionCookieValidator.md)