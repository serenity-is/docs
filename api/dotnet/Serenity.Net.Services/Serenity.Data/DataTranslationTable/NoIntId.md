# DataTranslationTable.NoIntId field

The value of [`EntityIdInt`](./EntityIdInt.md) for a record whose ID is not an integer. It is not reserved: a record with the ID zero is kept with it too, as the entity type tells the two apart.

```csharp
public const long NoIntId;
```

## See Also

* class [DataTranslationTable](../DataTranslationTable.md)