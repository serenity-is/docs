# IPasswordSignInPolicy.GetDenial method

Gets why the user can't sign in with the password, or null when the user can.

```csharp
public string? GetDenial(IUserDefinition user)
```

| parameter | description |
| --- | --- |
| user | The user, whose password is checked. |

## Return Value

The message, or null.

## See Also

* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* interface [IPasswordSignInPolicy](../IPasswordSignInPolicy.md)