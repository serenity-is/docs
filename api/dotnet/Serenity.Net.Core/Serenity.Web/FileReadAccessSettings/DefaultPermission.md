# FileReadAccessSettings.DefaultPermission property

The permission that lets the users who can't open the record of a file read it, when the field has no FileReadAccess attribute, or has one without a permission. Default is "*" for compat, e.g. anyone who has the address of a file can read it. Set it to "DENY" to allow only the users who can open the record, and use FileReadPermission for the fields whose files are for others too, e.g. the images of the products.

```csharp
public string? DefaultPermission { get; set; }
```

## See Also

* class [FileReadAccessSettings](../FileReadAccessSettings.md)