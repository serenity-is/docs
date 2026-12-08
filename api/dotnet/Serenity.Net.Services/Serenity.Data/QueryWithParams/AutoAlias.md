# QueryWithParams.AutoAlias method

Gets an automatically generated alias that is not registered, reserved by the joins of a source, or already handed out in this query tree, so that a source, e.g. of a subquery, does not depend on a fixed alias name.

```csharp
public string AutoAlias(string? prefix = null)
```

| parameter | description |
| --- | --- |
| prefix | Null for the T1, T2... aliases, which `SubQueryFrom` also uses, or a prefix of lowercase letters and underscores for an internal alias, e.g. of a behavior, that should not mix with the aliases of the application: "ls" gives x__ls, then x__ls2, x__ls3... Like the automatic parameters (@p1, @p2...), the x__ aliases are not meant to be written by hand. |

## Return Value

The alias.

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentException | The prefix is empty or has a character other than a-z and _. |
| InvalidOperationException | The query is frozen. |

## See Also

* class [QueryWithParams](../QueryWithParams.md)