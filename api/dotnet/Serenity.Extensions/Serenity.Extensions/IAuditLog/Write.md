# IAuditLog.Write method (1 of 2)

Writes an event. The user, the IP address, the user agent and the request ID that it doesn't set are taken from the current request.

```csharp
public long? Write(AuditEvent auditEvent, IDbConnection? connection = null)
```

| parameter | description |
| --- | --- |
| auditEvent | The event. |
| connection | A connection to the database of the log to write it with, e.g. the one of a unit of work when the log is in the same database, so that it is written in its transaction and only if it commits. It is written with a connection of its own when null. |

## Return Value

The ID of the event, or null when it is not written, e.g. as the log is turned off.

## See Also

* class [AuditEvent](../AuditEvent.md)
* interface [IAuditLog](../IAuditLog.md)

---

# IAuditLog.Write method (2 of 2)

Writes an event of a unit of work, only if it commits: in its transaction when the log is in the database of the record, else after it commits, which is what it does by default. An error of an event that is written after the commit doesn't reach the caller, as the change is done.

```csharp
public void Write(AuditEvent auditEvent, IUnitOfWork unitOfWork, Type rowType)
```

| parameter | description |
| --- | --- |
| auditEvent | The event. |
| unitOfWork | The unit of work that changes the record. |
| rowType | The type of the row that the unit of work changes, whose connection tells the database. |

## See Also

* class [AuditEvent](../AuditEvent.md)
* interface [IUnitOfWork](../../../Serenity.Net.Services/Serenity.Data/IUnitOfWork.md)
* interface [IAuditLog](../IAuditLog.md)