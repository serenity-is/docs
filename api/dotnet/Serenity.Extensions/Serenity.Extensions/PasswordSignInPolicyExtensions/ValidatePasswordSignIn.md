# PasswordSignInPolicyExtensions.ValidatePasswordSignIn method

Throws a validation error with the [`PasswordSignInDeniedCode`](./PasswordSignInDeniedCode.md) code when a user can't sign in with the password, see [`GetPasswordSignInDenial`](./GetPasswordSignInDenial.md).

```csharp
public static void ValidatePasswordSignIn(this IServiceProvider services, string username)
```

| parameter | description |
| --- | --- |
| services | The services, with the policies. |
| username | The username. |

## See Also

* class [PasswordSignInPolicyExtensions](../PasswordSignInPolicyExtensions.md)