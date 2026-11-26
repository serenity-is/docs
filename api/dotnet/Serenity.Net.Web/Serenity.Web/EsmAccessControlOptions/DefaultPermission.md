# EsmAccessControlOptions.DefaultPermission property

The permission of entry points that do not match any other rule. Default is "?", e.g. logged-in users. Like other permissions, an empty value is invalid and denies access.

```csharp
public string DefaultPermission { get; set; }
```

## See Also

* class [EsmAccessControlOptions](../EsmAccessControlOptions.md)