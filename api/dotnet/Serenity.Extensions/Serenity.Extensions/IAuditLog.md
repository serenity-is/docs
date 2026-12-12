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
| [UpdateLabels](IAuditLog/UpdateLabels.md)(…) | Sets the labels of an event that is written, and of the detail records of its changes, e.g. the ones with the name of a record that a foreign key refers to, which is found after the transaction of a save commits. Does nothing by default. |
| [Write](IAuditLog/Write.md)(…) | Writes an event. The user, the IP address, the user agent and the request ID that it doesn't set are taken from the current request. (2 methods) |

## See Also

* **Source:** *[IAuditLog.cs](https://github.com/serenity-is/Serenity/blob/db6097f4508182f32ca00f9935b23aee0786c264/common-features/src/extensions/Modules/AuditLog/IAuditLog.cs)*