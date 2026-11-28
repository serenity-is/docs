# PasswordGrantPolicyExtensions.GetPasswordGrantDenial method

Gets why a user can't get a token with the password, from the first policy that refuses it, or null when the user can, after the password is checked. The sign-in policies are asked first, as anything that refuses a sign-in with the password refuses a token too.

```csharp
public static string? GetPasswordGrantDenial(this IServiceProvider services, string username)
```

| parameter | description |
| --- | --- |
| services | The services, with the policies. |
| username | The username. |

## Return Value

The message, or null.

## See Also

* class [PasswordGrantPolicyExtensions](../PasswordGrantPolicyExtensions.md)