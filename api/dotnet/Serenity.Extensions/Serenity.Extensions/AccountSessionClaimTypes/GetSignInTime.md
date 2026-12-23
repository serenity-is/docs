# AccountSessionClaimTypes.GetSignInTime method

Gets the time that a signed-in user signed in, or null when it is not known, e.g. for a cookie of an earlier version.

```csharp
public static DateTime? GetSignInTime(this ClaimsPrincipal? user)
```

| parameter | description |
| --- | --- |
| user | The user. |

## See Also

* class [AccountSessionClaimTypes](../AccountSessionClaimTypes.md)