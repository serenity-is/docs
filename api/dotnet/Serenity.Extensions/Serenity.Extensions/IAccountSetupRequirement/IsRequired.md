# IAccountSetupRequirement.IsRequired method

Whether the user must do it now. It is called on each request of a signed in user, so it should be fast, e.g. use the cached user definition.

```csharp
public bool IsRequired(ClaimsPrincipal user)
```

| parameter | description |
| --- | --- |
| user | The signed in user. |

## See Also

* interface [IAccountSetupRequirement](../IAccountSetupRequirement.md)