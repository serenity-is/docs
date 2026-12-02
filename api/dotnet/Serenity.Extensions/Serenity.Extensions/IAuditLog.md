# IAuditLog interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Writes the entries of the audit log: what users did, to which record, and the changes of its fields. The audit log of Serenity.Pro.Extensions keeps them in a table, which its Audit Log page and the history of a record show.

```csharp
public interface IAuditLog
```

## Members

| name | description |
| --- | --- |
| [UpdateChangeTexts](IAuditLog/UpdateChangeTexts.md)(…) | Sets the texts of the values of the changes of an event that is written, e.g. the names of the records that the IDs of foreign keys refer to, which are found after the transaction of a save commits, so that finding them doesn't hold its locks. The changes are the ones of the event, in their order; the ones without texts are left as they are. |
| [Write](IAuditLog/Write.md)(…) | Writes an event. The user, the IP address, the user agent and the request ID that it doesn't set are taken from the current request. |

## See Also

* **Source:** *[IAuditLog.cs](https://github.com/serenity-is/Serenity/blob/668158679c2aac759f28f92e8f8ec849de3706d0/common-features/src/extensions/Modules/AuditLog/IAuditLog.cs)*