# EsmAccessControlOptions.MissingManifestAllowedPaths property

Semicolon separated patterns of the full request paths of `esm` folders that are served without access control when they have no manifest, whatever [`MissingManifestPermission`](./MissingManifestPermission.md) is, e.g. `/lib/**` for the libraries under `wwwroot/lib`. A pattern is matched against the path of the folder with a trailing slash, e.g. `/lib/some-library/esm/`.

```csharp
public string? MissingManifestAllowedPaths { get; set; }
```

## See Also

* class [EsmAccessControlOptions](../EsmAccessControlOptions.md)