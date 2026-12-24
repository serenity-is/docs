# SaveRequestHandlerBase&lt;TRow,TSaveRequest,TSaveResponse&gt;.HandleNonEditable method

Handles assignment to a non-editable field. If the field did not change in an update operation, it will be ignored by clearing the assignment. For non-table fields, and fields that are never selected, it will also be ignored.

```csharp
protected virtual void HandleNonEditable(Field field)
```

| parameter | description |
| --- | --- |
| field | The field to handle. |

## See Also

* class [Field](../../Serenity.Data/Field.md)
* class [SaveRequestHandlerBase&lt;TRow,TSaveRequest,TSaveResponse&gt;](../SaveRequestHandlerBase-3.md)