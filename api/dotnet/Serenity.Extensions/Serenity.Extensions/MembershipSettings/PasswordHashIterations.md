# MembershipSettings.PasswordHashIterations property

The number of rounds that the [`IPasswordHashService`](../IPasswordHashService.md) hashes a password with, 210,000 by default. More rounds make the passwords harder to guess from a stolen database, and signing in slower. When it is raised, the hash of a user is renewed at the next sign-in.

```csharp
public int PasswordHashIterations { get; set; }
```

## See Also

* class [MembershipSettings](../MembershipSettings.md)