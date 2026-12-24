# MasterDetailRelationAttribute.MasterKeyField property

Optional: override the default behaviour and use a different master id (PK) field (i.e. from a unique constraint)

```csharp
public string? MasterKeyField { get; set; }
```

## Remarks

The field must have a unique index, as a record that takes the key of another one also takes its details, and can change or delete them. If users can change the key, the foreign key of the details should be ON UPDATE CASCADE.

## See Also

* class [MasterDetailRelationAttribute](../MasterDetailRelationAttribute.md)