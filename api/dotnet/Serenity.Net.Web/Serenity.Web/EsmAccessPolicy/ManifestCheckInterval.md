# EsmAccessPolicy.ManifestCheckInterval property

How often the manifest of an `esm` folder is checked for changes, e.g. while tsbuild is watching in development. Default is 2 seconds.

```csharp
public TimeSpan ManifestCheckInterval { get; set; }
```

## See Also

* class [EsmAccessPolicy](../EsmAccessPolicy.md)