# UpdatableExtensionAttribute.CascadeDelete property

Delete extension record if this record is deleted. If this record uses soft delete, the extension record is kept unless [`ForceCascadeDelete`](./ForceCascadeDelete.md) is also true, as this record might be undeleted.

```csharp
public bool CascadeDelete { get; set; }
```

## See Also

* class [UpdatableExtensionAttribute](../UpdatableExtensionAttribute.md)