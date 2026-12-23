# BaseUniqueConstraintSaveBehavior.ValidateUndeleteUniqueConstraint method

Throws a unique violation error if there is another record with the same values as the one that is undeleted. The deleted records are not in the check, so it is only needed if they were not in the check of the save.

```csharp
protected virtual void ValidateUndeleteUniqueConstraint(IUndeleteRequestHandler handler, 
    IEnumerable<Field> fields, ITextLocalizer localizer, string? errorMessage = null)
```

| parameter | description |
| --- | --- |
| handler | The undelete request handler |
| fields | The list of unique constraint fields |
| localizer | Text localizer |
| errorMessage | Error message |

## See Also

* interface [IUndeleteRequestHandler](../IUndeleteRequestHandler.md)
* class [Field](../../Serenity.Data/Field.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [BaseUniqueConstraintSaveBehavior](../BaseUniqueConstraintSaveBehavior.md)