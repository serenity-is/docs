# IPasswordGrantPolicy.GetDenial method

Gets why the user can't get a token with the password, or null when the user can.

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
* interface [IPasswordGrantPolicy](../IPasswordGrantPolicy.md)