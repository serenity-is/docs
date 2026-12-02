# IAuditLog.Write method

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