# AuditEvent class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

An entry of the audit log: something a user did, e.g. saved a record, signed in or exported a list, with the record it was done to and the changes of its fields. See [`IAuditLog`](./IAuditLog.md).

```csharp
public class AuditEvent
```

## Public Members

| name | description |
| --- | --- |
| [AuditEvent](AuditEvent/AuditEvent.md)() | The default constructor. |
| [Action](AuditEvent/Action.md) { get; set; } | Gets or sets what was done, one of [`AuditActions`](./AuditActions.md), e.g. [`Update`](./AuditActions/Update.md), or a code of the application's own. |
| [Changes](AuditEvent/Changes.md) { get; set; } | Gets or sets the changes of the fields, of the record or of the detail records saved with it. |
| [Data](AuditEvent/Data.md) { get; set; } | Gets or sets more about it as JSON, e.g. the number of rows of an export. |
| [DisplayName](AuditEvent/DisplayName.md) { get; set; } | Gets or sets the display name of the user who did it, kept as it was then. |
| [EntityId](AuditEvent/EntityId.md) { get; set; } | Gets or sets the ID of the record it was done to, in its invariant text. |
| [EntityLabel](AuditEvent/EntityLabel.md) { get; set; } | Gets or sets a label of the record as it was then, e.g. its name, so that it reads well after the record is renamed or deleted. |
| [EntityType](AuditEvent/EntityType.md) { get; set; } | Gets or sets the type of the record it was done to, the row identifier of its row, e.g. "Northwind.Order". |
| [Failed](AuditEvent/Failed.md) { get; set; } | Gets or sets whether it failed, e.g. a sign-in with a wrong password. |
| [IPAddress](AuditEvent/IPAddress.md) { get; set; } | Gets or sets the IP address it came from. The address of the current request is used when it is not set. |
| [Method](AuditEvent/Method.md) { get; set; } | Gets or sets how it was done, e.g. "Password" or "Microsoft" for a sign-in, or "xlsx" for an export. |
| [Reason](AuditEvent/Reason.md) { get; set; } | Gets or sets why it was done or why it failed, e.g. the reason a sign-in failed, or a note of the user. |
| [RequestId](AuditEvent/RequestId.md) { get; set; } | Gets or sets the ID of the request it was done in, which relates the events of a request. The identifier of the current request is used when it is not set. |
| [Time](AuditEvent/Time.md) { get; set; } | Gets or sets when it happened, in UTC. The time of writing is used when it is not set. |
| [UserAgent](AuditEvent/UserAgent.md) { get; set; } | Gets or sets the user agent it came from. The user agent of the current request is used when it is not set. |
| [UserId](AuditEvent/UserId.md) { get; set; } | Gets or sets the ID of the user who did it, in its invariant text. The user of the current request is used when it, and [`Username`](./AuditEvent/Username.md), are not set. |
| [Username](AuditEvent/Username.md) { get; set; } | Gets or sets the username of the user who did it, kept as it was then. |

## See Also

* **Source:** *[AuditEvent.cs](https://github.com/serenity-is/Serenity/blob/2293509409817b7e5d7de05a4ce7e392d77c1c31/common-features/src/extensions/Modules/AuditLog/AuditEvent.cs)*