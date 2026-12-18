# The History of a Work Order

"Who changed the due date?" Sooner or later someone asks this. The good news is that your application has been keeping the answer since
the first chapter.

## The History Tab

Open the work order *Pressure drops while pressing*, and go to its **History** tab. It lists what you did to it in this tutorial, with who
did it and when, e.g. the technician it was assigned to, and the parts that were added.

Change its priority and due date, save it, and look again. The new entry has both fields, with their old and new values.

The lists at the top filter the history by field and by person, so the question above takes two clicks.

<video alt="Changing a work order, and finding the change in its history" controls preload="metadata" poster="img/09-history-of-a-work-order/09a-who-changed-the-due-date-poster.webp" data-scene="img/09-history-of-a-work-order/09a-who-changed-the-due-date.scene.json">
  <source src="img/09-history-of-a-work-order/09a-who-changed-the-due-date.mp4" type="video/mp4" />
</video>

Then set the priority and the due date back, as the next chapters look for the overdue work orders.

There is no code for this. The template logs the changes of every row that has an ID, as `appsettings.json` says:

```json
"AuditLog": {
  "DataAudit": {
    "Mode": "OptOut"
  }
}
```

The save handler writes the log, so it also has the changes that don't come from a dialog, like the ones of your bulk update.

## Choosing What Is Logged

Two attributes leave something out:

| Attribute | On | What it leaves out |
| --- | --- | --- |
| `[DataAuditLog(false)]` | A row | All its changes, e.g. of a table with temporary data |
| `[Audited(false)]` | A property | The changes of this field |

This application needs neither.

## Who Can See It

The users who can read a work order can also read its history. If the technicians should not see it, you can give the history a
permission of its own in `WorkOrderRow.cs`, e.g. `[HistoryPermission("Maintenance:History")]`, and grant it on the *Roles* page. We leave
it as it is in this tutorial.

## The Audit Log Page

The history is about one record. *Administration / Audit Log* has the changes of all of them, and what happened to the accounts, e.g. the
roles that you gave to Kevin and Maria. Filter it by a person, a period or an action, and click an event for its details.

![The changes of the work orders in the audit log](img/09-history-of-a-work-order/09-audit-log.webp)

[Audit Log](../../startsharp/features/data-audit-log.md) explains the settings, and how to write events of your own.

Next: [Reminding of Overdue Work](10-reminding-of-overdue-work.md).
