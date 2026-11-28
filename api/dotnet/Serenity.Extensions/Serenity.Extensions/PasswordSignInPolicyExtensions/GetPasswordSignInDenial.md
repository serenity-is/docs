# PasswordSignInPolicyExtensions.GetPasswordSignInDenial method

Gets why a user can't sign in with the password, from the first policy that refuses it, or null when the user can, e.g. after the password is checked.

```csharp
public static string? GetPasswordSignInDenial(this IServiceProvider services, string username)
```

| parameter | description |
| --- | --- |
| services | The services, with the policies. |
| username | The username. |

## Return Value

The message, or null.

## See Also

* class [PasswordSignInPolicyExtensions](../PasswordSignInPolicyExtensions.md)