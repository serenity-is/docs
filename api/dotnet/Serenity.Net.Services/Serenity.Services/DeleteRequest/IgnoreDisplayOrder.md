# DeleteRequest.IgnoreDisplayOrder property

Gets or sets a value indicating whether the display orders of the remaining records in the group should be left as they are. This is a server side only option and is ignored in client JSON, intended for services that delete all records of the group.

```csharp
public bool IgnoreDisplayOrder { get; set; }
```

## See Also

* class [DeleteRequest](../DeleteRequest.md)