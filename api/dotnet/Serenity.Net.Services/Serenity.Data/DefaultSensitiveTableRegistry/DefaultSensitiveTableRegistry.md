# DefaultSensitiveTableRegistry constructor (1 of 2)

Creates a registry of some patterns. It is not public, as the dependency injection would not know which of the constructors to use.

```csharp
protected DefaultSensitiveTableRegistry(IEnumerable<string> patterns)
```

| parameter | description |
| --- | --- |
| patterns | The patterns, e.g. "aud_*" or "dbo.Users". |

## See Also

* class [DefaultSensitiveTableRegistry](../DefaultSensitiveTableRegistry.md)

---

# DefaultSensitiveTableRegistry constructor (2 of 2)

Creates the registry of the rows and the assemblies of a type source.

```csharp
public DefaultSensitiveTableRegistry(ITypeSource typeSource)
```

| parameter | description |
| --- | --- |
| typeSource | The type source. |

## See Also

* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* class [DefaultSensitiveTableRegistry](../DefaultSensitiveTableRegistry.md)