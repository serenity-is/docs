# AuditActions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The actions of the audit log, see [`Action`](./AuditEvent/Action.md). The events of the accounts use the names of [`AccountEventKind`](./AccountEventKind.md), e.g. "SignedIn", see [`ForAccountEvent`](./AuditActions/ForAccountEvent.md).

```csharp
public static class AuditActions
```

## Public Members

| name | description |
| --- | --- |
| static [AccountEvents](AuditActions/AccountEvents.md) { get; } | The actions of the events of the accounts, the names of [`AccountEventKind`](./AccountEventKind.md). |
| const [Delete](AuditActions/Delete.md) | A record was deleted. |
| const [Export](AuditActions/Export.md) | A list or a report was exported. |
| const [Insert](AuditActions/Insert.md) | A record was created. |
| const [PermissionChange](AuditActions/PermissionChange.md) | The permissions or the roles of a user or a role were changed. |
| const [Update](AuditActions/Update.md) | A record was changed. |
| static [ForAccountEvent](AuditActions/ForAccountEvent.md)(…) | Gets the action of an event of an account, the name of its kind, e.g. "SignedIn". |
| static [ToAccountEvent](AuditActions/ToAccountEvent.md)(…) | Gets the kind of the event of an account that an action is, or null when it is not one. |

## See Also

* **Source:** *[AuditActions.cs](https://github.com/serenity-is/Serenity/blob/2293509409817b7e5d7de05a4ce7e392d77c1c31/common-features/src/extensions/Modules/AuditLog/AuditActions.cs)*