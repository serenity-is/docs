# AccountSessionClaimTypes.SignInTime field

The claim of a sign-in cookie with the time the user signed in, as UTC ticks. Unlike the time that the cookie was issued, it stays the same when the cookie is renewed, or the user returns from an impersonation.

```csharp
public const string SignInTime;
```

## See Also

* class [AccountSessionClaimTypes](../AccountSessionClaimTypes.md)