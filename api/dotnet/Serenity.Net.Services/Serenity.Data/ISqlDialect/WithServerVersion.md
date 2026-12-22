# ISqlDialect.WithServerVersion method

Returns a copy of this dialect for a server of the specified version. Dialects that take a version override this method; the default throws.

```csharp
public ISqlDialect WithServerVersion(Version? version)
```

| parameter | description |
| --- | --- |
| version | The version of the server, or null when it is not known. |

## Return Value

The dialect for that version.

## See Also

* interface [ISqlDialect](../ISqlDialect.md)