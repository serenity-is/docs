# IImpersonationPolicy.Check method

Decides whether the impersonator, the current user, can impersonate the target. It is asked at the start, and again at each request of the impersonation, which ends when it isn't allowed anymore. So it should be fast, and use *impersonator* instead of the user of the HTTP context.

```csharp
public ImpersonationDecision Check(ClaimsPrincipal impersonator, IUserDefinition target, 
    out string? reason)
```

| parameter | description |
| --- | --- |
| impersonator | The user who would impersonate, who is the current user. |
| target | The user who would be impersonated. |
| reason | Why, for a denial, localized. |

## See Also

* enum [ImpersonationDecision](../ImpersonationDecision.md)
* interface [IUserDefinition](../../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* interface [IImpersonationPolicy](../IImpersonationPolicy.md)