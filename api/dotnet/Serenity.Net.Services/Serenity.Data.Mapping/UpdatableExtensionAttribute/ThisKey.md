# UpdatableExtensionAttribute.ThisKey property

Name of the key field in this table. If not specified, ID field of this table will be used.

```csharp
public string? ThisKey { get; set; }
```

## Remarks

If this is not the ID field, an extension record must belong to only one record, as anyone who can save a record with its key can change it, or delete it with [`CascadeDelete`](./CascadeDelete.md). So the field needs a unique index, or should not be insertable and updatable, e.g. [Insertable(false), Updatable(false)]. It is still set when the extension record is created.

## See Also

* class [UpdatableExtensionAttribute](../UpdatableExtensionAttribute.md)