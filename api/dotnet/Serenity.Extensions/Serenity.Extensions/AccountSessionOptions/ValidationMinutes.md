# AccountSessionOptions.ValidationMinutes property

How often, in minutes, the session of a sign-in cookie is checked, so a session that is signed out elsewhere, or a user who is deactivated, is signed out within this time. 1 by default.

```csharp
public double ValidationMinutes { get; set; }
```

## See Also

* class [AccountSessionOptions](../AccountSessionOptions.md)