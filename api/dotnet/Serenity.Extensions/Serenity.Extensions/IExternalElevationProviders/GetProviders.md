# IExternalElevationProviders.GetProviders method

Gets the providers that a user can confirm a sensitive action with.

```csharp
public IReadOnlyList<ExternalElevationProvider> GetProviders(ClaimsPrincipal user)
```

| parameter | description |
| --- | --- |
| user | The user, who is the current user. |

## See Also

* class [ExternalElevationProvider](../ExternalElevationProvider.md)
* interface [IExternalElevationProviders](../IExternalElevationProviders.md)