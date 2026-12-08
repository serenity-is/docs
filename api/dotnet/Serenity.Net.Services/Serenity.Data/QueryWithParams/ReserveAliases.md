# QueryWithParams.ReserveAliases method

Reserves alias names that may be registered later, like the joins declared by a row that are only added when a field referencing them is used, so that [`AutoAlias`](./AutoAlias.md) does not hand them out. The names are kept in the root query.

```csharp
protected void ReserveAliases(IEnumerable<string> aliases)
```

| parameter | description |
| --- | --- |
| aliases | The alias names to reserve. |

## See Also

* class [QueryWithParams](../QueryWithParams.md)