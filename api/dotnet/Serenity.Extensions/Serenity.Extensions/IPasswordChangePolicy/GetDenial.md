# IPasswordChangePolicy.GetDenial method

Gets why the user can't change the password here, or null when the user can.

```csharp
public string? GetDenial(IUserDefinition user)
```

| parameter | description |
| --- | --- |
| user | The user. |

## Return Value

The message, or null.

## See Also

* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* interface [IPasswordChangePolicy](../IPasswordChangePolicy.md)