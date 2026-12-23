# BaseUniqueConstraintSaveBehavior.ValidateUndeleteUniqueConstraintAsync method

```csharp
protected virtual Task ValidateUndeleteUniqueConstraintAsync(IUndeleteRequestHandler handler, 
    IEnumerable<Field> fields, ITextLocalizer localizer, string? errorMessage = null, 
    CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| handler | The undelete request handler |
| fields | The list of unique constraint fields |
| localizer | Text localizer |
| errorMessage | Error message |
| cancellationToken | Cancellation token |

## See Also

* interface [IUndeleteRequestHandler](../IUndeleteRequestHandler.md)
* class [Field](../../Serenity.Data/Field.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [BaseUniqueConstraintSaveBehavior](../BaseUniqueConstraintSaveBehavior.md)