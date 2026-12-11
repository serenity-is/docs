# IAuditLog.UpdateLabels method

Sets the labels of an event that is written, and of the detail records of its changes, e.g. the ones with the name of a record that a foreign key refers to, which is found after the transaction of a save commits. Does nothing by default.

```csharp
public void UpdateLabels(long eventId, AuditEvent auditEvent)
```

| parameter | description |
| --- | --- |
| eventId | The ID of the event. |
| auditEvent | The event, with its changes in the order they were written. |

## See Also

* class [AuditEvent](../AuditEvent.md)
* interface [IAuditLog](../IAuditLog.md)