# IImpersonationManager.GetDenial method

Gets why the impersonator can't impersonate the target, localized, or null when the impersonator can.

```csharp
public string? GetDenial(ClaimsPrincipal impersonator, IUserDefinition target)
```

| parameter | description |
| --- | --- |
| impersonator | The user who would impersonate, who is the current user. |
| target | The user who would be impersonated. |

## See Also

* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* interface [IImpersonationManager](../IImpersonationManager.md)