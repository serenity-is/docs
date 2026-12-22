# ConnectionStringInfo.SetDetectedServerVersion method

Sets the version that was read from the server, once: the [`Dialect`](./Dialect.md) becomes a copy for that version. The later calls do nothing.

```csharp
public bool SetDetectedServerVersion(Version? version)
```

| parameter | description |
| --- | --- |
| version | The version, or null when the server didn't tell it, which is not asked again. |

## Return Value

True for the first call.

## See Also

* class [ConnectionStringInfo](../ConnectionStringInfo.md)