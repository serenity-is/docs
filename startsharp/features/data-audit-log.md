# Audit Log

The audit log of StartSharp records who did what, when and from where: the inserts, updates and deletes of the records,
with the old and new values of their fields, the changes of the permissions and the roles, and the events of the
accounts, e.g. the sign-ins, the failed sign-ins and the password changes. An administrator sees them all on the Audit Log page, and a user who may see the history of a
record sees it on the History tab of its dialog.

<video alt="The Audit Log page, with the details of a change of an order and of the permissions of a role" controls preload="metadata" poster="img/audit-log-poster.webp" data-scene="img/audit-log.scene.json">
  <source src="img/audit-log.mp4" type="video/mp4" />
</video>

## Setup

`services.AddAccountEventLog()` adds the audit log, and so does `services.AddAuditLog()` on its own. It writes to the
`aud_Events` and `aud_Changes` tables, which a migration creates in the database of the `ProAuditLog` connection key; the
key falls back to `ProExtensions`, and then to `Default`. The `AuditLogMigrations` feature key turns the migration off.

The settings are in the `AuditLog` section:

| Setting | Default | |
|---|---|---|
| `Enabled` | `true` | Whether events are written. |
| `RetentionDays` | `0` | How many days the events are kept, other than the ones of the accounts; `0` keeps them, as the history of a record is often needed for years. The account events keep the retention of the `AccountEventLog` section. |
| `KeepClientInfo` | `true` | Whether the IP address and the user agent of the requests are kept. The ID of the request is kept anyway, as it only relates the events of a request. |
| `ViewPermission` | `Administration:AuditLog` | The permission to see the whole log, and where the events came from in the history of a record. |
| `HistoryPermission` | none | A permission that the history of a record needs besides the one of its row, e.g. to show it to the managers only. |
| `SecurityPermission` | `Administration:Security` | The permission to see the permission changes in the history of a record. |
| `HistoryService` | `Administration/AuditLog/History` | The service that the History tab reads, or empty for no History tab. |
| `DataAudit` | | Which entities are logged, see below. |

StartSharp's `Administration:AuditLog` permission can only be granted by a super admin.

## Which Records Are Logged

A row with `[DataAuditLog]` has its inserts, updates and deletes logged:

```cs
[DataAuditLog]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow, INameRow
```

The `AuditLog:DataAudit` settings change which rows are logged, without changing their attributes:

```json
"AuditLog": {
  "DataAudit": {
    "Mode": "OptOut",
    "Exclude": [ "Northwind.Region", "job_*" ],
    "Include": [ "Northwind.Customer" ]
  }
}
```

- `Mode` is `OptIn` by default, which logs the rows with `[DataAuditLog]`. `OptOut` logs every row that has an ID, but
  the ones with `[DataAuditLog(false)]`.
- `Include` and `Exclude` name the rows that are logged, or not, whatever their attributes and the mode say: by their
  entity type, e.g. `Northwind.Customer`, or their table name, e.g. `Customers`, where `*` matches any text. A row that
  both name is not logged.
- `[DataAuditLog(false)]` marks a row that is never logged by default, e.g. a table of a log or a queue, so that
  `OptOut` leaves it out. The tables of the logs, queues, sessions and tokens of the Pro features have it, and the log
  of a capture log (`ICaptureLogRow`) is treated so without it.

So the order is: `Exclude`, `Include`, the attribute of the row, a capture log, and the mode. The rows of the audit log
itself and the rows without an ID are never logged. A change of the settings applies after the application restarts.

These settings are only about the changes of the records: the events of the accounts and the changes of the permissions
and the roles are logged anyway.

### Which Fields

The table fields of a logged row are logged, with their old and new values:

- `[Audited(false)]` leaves a field out.
- `[Audited(KeepValues = false)]` logs that a field changed, but not its values, e.g. for a field whose values are private.
  The fields named like a password or a secret, e.g. `PasswordHash` or `ClientSecret`, are treated so anyway, and
  so are the ones with `[MinSelectLevel(SelectLevel.Never)]`.
- The fields that log who inserted or updated the record and when (`IInsertLogRow`, `IUpdateLogRow`) are not logged, as
  the event itself has them.
- A value of a class, e.g. of a `JsonField`, is kept as its JSON, and compared by it.

The value of a foreign key is kept with the name of the record it refers to, e.g. `3` with *Federal Shipping*. The names
are read after the transaction of the save commits, so that their queries don't hold its locks, and set on the event
then. An enum value is shown with its text in the language of the reader.

### Master and Detail Records

The changes of the detail records that are saved with their master, e.g. the lines of an order, are changes of the event
of the master, with the name of the line, or its type and ID when its name field isn't loaded, e.g.
*Order Detail 35 · Quantity*. A detail record that is saved on its own is
logged as an update of its master. When it is moved to another master, both masters have it in their history.

### Permission Changes

The changes of who can do what are logged as *Permission change* events:

- The permissions added to and removed from a role, on the role.
- The permissions granted to, revoked from, or no longer set for a user, on the user.
- The roles given to and taken from a user, on both the user and the role, so that the history of each shows them. Adding
  a user to a role writes two events, with the same request.
- What goes with a role or a user that is deleted, before the event of the delete.

The handlers of the `Administration` module write them with the methods of the `PermissionAuditHelper` class. If your
own code changes the `RolePermissions`, `UserPermissions` or `UserRoles` table, call them too:

```cs
auditLog?.WriteUserRoles(uow, added: [(userId, roleId)], removed: []);
```

### Settings

A change on the *Settings* page is logged with the names of the changed settings, but not their values, as they can be private.

## Exports

The log has an event for each Excel, CSV and PDF export, with the user, the list or the report, the format, and the number of rows when it
is known:

- The exports of the grids, including the PDF files that the browser writes.
- The files that your service endpoints return, e.g. by a `ListExcel` action.
- The downloads of the reports, and the scheduled reports, once for each email, as an export of the user who scheduled them.

An export that is denied, or fails, is logged as a failure with its reason, e.g. *AccessDenied*. This includes a scheduled report that
could not be sent, once for each try. The parameters of a report are not kept, as they may have
private data. A report that is only shown or printed in the browser is not an export.

The files of other controllers are not logged by default. Add `[AuditExport]` to the ones that are exports, and `[AuditExport(false)]` to a
file of a service endpoint that is not one, e.g. an empty template:

```cs
[AuditExport]
public ActionResult PriceList() => File(CreatePriceList(), "application/pdf", "PriceList.pdf");
```

## The Audit Log Page

The Audit Log page (`Administration/AuditLog`) lists the events, newest first, grouped by day, with a chart of the
activity of the period. They can be filtered by text, person, action, record and period, or to the failures and the
security events only, and exported to CSV. An event opens its details: the changes of its fields, who did it, from
which address and browser, the event as JSON, and buttons that list the events of the same request or of the same
record, and open the record.

## The History of a Record

The dialog of a logged row, and the page of a user or a role, has a History tab, with the events of its record grouped by day, the changes of each, and
filters by field and by person.

<video alt="The History tab of an order, with all the changes, then only the ones of a field" controls preload="metadata" poster="img/audit-log-history-poster.webp" data-scene="img/audit-log-history.scene.json">
  <source src="img/audit-log-history.mp4" type="video/mp4" />
</video>

The history of a record needs the permission of its row: its `[HistoryPermission]`, else its `[ReadPermission]`, see
[Authorization](../../framework/authorization.md#history-permission), and `AuditLog:HistoryPermission` when it is set.
The record itself must be one that the user can retrieve, so that the rules of the row, e.g. of the tenants, apply.
In the history, the events of an account need the `AccountEventLog:ViewPermission`, unless they are of the user's own
account, and the permission changes need `AuditLog:SecurityPermission`. Where an event came from is only shown with
`AuditLog:ViewPermission`, and without it, the filters of a request by those fields are ignored too.

The tab is a [dialog addon](../../dialogs/dialog-addons.md) of the Pro extensions (`AuditHistoryAddonProvider`), and
the records of the events are opened with [entity links](../../framework/entity-links.md).

## Writing Events

A feature can write events of its own with `IAuditLog`:

```cs
auditLog.Write(new AuditEvent
{
    Action = "Approve",
    EntityType = OrderRow.Fields.RowIdentifier,
    EntityId = orderId.ToString(CultureInfo.InvariantCulture),
    Changes = [new AuditChange { FieldName = "Status", OldValue = "Open", NewValue = "Approved" }]
});
```

With a unit of work and the type of the row that it changes, `auditLog.Write(auditEvent, uow, typeof(OrderRow))`, the
event is only written if the unit of work commits.

The user, the address and the request are filled from the current request when the event doesn't set them.

## Old Logs

The events of the account event log (`acc_Events`) and of the data audit log of the earlier versions (`DataAuditLog`)
are imported into the audit log by the *Audit log import* background job, a part at a time, and the old tables are kept.
Entries older than the retention of the audit log are not imported.
The old `DataAuditLogBehavior` doesn't write while the audit log is registered. The *Audit log cleanup* job removes the
events older than their retention.

On the public demo, the log shows made-up events of the employees of Northwind besides the real ones, and doesn't keep
the addresses of the visitors (`AddAuditLogSampleData()`).
