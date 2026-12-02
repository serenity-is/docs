# IAuditLog.UpdateChangeTexts method

Sets the texts of the values of the changes of an event that is written, e.g. the names of the records that the IDs of foreign keys refer to, which are found after the transaction of a save commits, so that finding them doesn't hold its locks. The changes are the ones of the event, in their order; the ones without texts are left as they are.

```csharp
public void UpdateChangeTexts(long eventId, IReadOnlyList<AuditChange> changes)
```

| parameter | description |
| --- | --- |
| eventId | The ID of the event. |
| changes | The changes of the event, in the order they were written. |

## See Also

* class [AuditChange](../AuditChange.md)
* interface [IAuditLog](../IAuditLog.md)