# PasswordChangePolicyExtensions.GetPasswordChangeDenial method (1 of 2)

Gets why a user can't change the password here, from the first policy that refuses it, or null when the user can.

```csharp
public static string? GetPasswordChangeDenial(this IServiceProvider services, IUserDefinition? user)
```

| parameter | description |
| --- | --- |
| services | The services, with the policies. |
| user | The user. Null is not refused. |

## Return Value

The message, or null.

## See Also

* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* class [PasswordChangePolicyExtensions](../PasswordChangePolicyExtensions.md)

---

# PasswordChangePolicyExtensions.GetPasswordChangeDenial method (2 of 2)

Gets why a user can't change the password here, by the ID of the user, see [`GetPasswordChangeDenial`](./GetPasswordChangeDenial.md).

```csharp
public static string? GetPasswordChangeDenial(this IServiceProvider services, string? userId)
```

| parameter | description |
| --- | --- |
| services | The services, with the policies. |
| userId | The ID of the user. |

## Return Value

The message, or null.

## See Also

* class [PasswordChangePolicyExtensions](../PasswordChangePolicyExtensions.md)