# Built-in Service Behaviors

Serenity ships a set of built-in features that are implemented as service behaviors (see [Service Behaviors](behaviors.md)). These are enabled by decorating your row or field with an attribute, or by implementing a marker interface — you only need to wire them up once, and they run for every matching request handler.

| Feature | How it's enabled | What it does |
| --- | --- | --- |
| **Insert/Update Log** | Implement `ILoggingRow` (or the insert/update log interfaces) | Fills `InsertUserId`, `InsertDate`, `UpdateUserId`, `UpdateDate` automatically |
| **Capture Log** | `[CaptureLog(typeof(LogRow))]` on the row | Writes an audit trail of who changed what, and when |
| **Localization** | `[SharedLocalization]` or `[LocalizationRow(typeof(LangRow))]` on the row | Stores per-language values in a shared translations table or a localization table |
| **Master-Detail** | `[MasterDetailRelation("ForeignKey")]` on a `List<DetailRow>` property | Persists child rows when the parent is saved |
| **Linking Set** | `[LinkingSetRelation(typeof(LinkRow), "ThisKey", "ItemKey")]` on a `List<int>` property | Syncs a many-to-many link table when the parent is saved |
| **Unique Constraints** | `[Unique]` on a field or `[UniqueConstraint]` on the row | Checks uniqueness before save |
| **Updatable Extension** | `[UpdatableExtension("alias", typeof(ExtensionRow))]` on the row | Persists fields from a joined detail table |
| **Display Order** | Implement `IDisplayOrderRow` | Maintains an ordered list and renumbers on save/delete/undelete |
| **Parent Validation** | `IParentIdRow` on the row | Validates that a referenced parent record is not deleted |
| **SQL Exception Humanization** | Automatic (implicit behavior) | Converts database constraint violations into localized validation errors |

## Insert/Update Log

The `UpdateInsertLogBehavior` automatically sets the standard audit fields on rows that implement the insert/update logging interfaces (`IInsertDateRow`, `IInsertUserIdRow`, `IUpdateDateRow`, `IUpdateUserIdRow`). [ILoggingRow](../api/dotnet/Serenity.Net.Services/Serenity.Data/ILoggingRow.md) combines `IUpdateLogRow` and `IInsertLogRow`:

```cs
public interface ILoggingRow : IUpdateLogRow, IInsertLogRow
{
}
```

On Create, the behavior fills the insert fields (`InsertDate`, `InsertUserId`) and on Update it fills the update fields (`UpdateDate`, `UpdateUserId`). It requires no attribute — just make your row implement the relevant interface. The easiest way is to derive from the `LoggingRow<TFields>` base class in `Serenity.Extensions.Entities`:

```cs
using Serenity.Extensions.Entities;

public class MyRowFields : LoggingRowFields
{
}

public sealed class MyRow : LoggingRow<MyRowFields>, IIdRow
{
    // your own fields
}
```

The `LoggingRow` base class exposes the four audit fields (`InsertUserId`, `InsertDate`, `UpdateUserId`, `UpdateDate`) and implements `ILoggingRow` for you. You can also implement the interfaces yourself if your field names differ.

> `LoggingRow`'s `InsertDate` / `UpdateDate` fields are annotated with `[DateTimeKind(DateTimeKind.Utc)]` and stored in UTC. The `InsertUserId` / `UpdateUserId` fields are `object`-typed, so the user ID type can follow the configured `UserEntityOptions` (int, long, Guid or string) — see [Configurable User ID Mapping](../framework/data-access/mapping.md#configurable-user-id-mapping).

The behavior writes the user who is *responsible* for the change: during [impersonation](../framework/authorization.md#impersonation-in-the-same-browser)
that is the impersonator, not the impersonated user, which `ClaimsPrincipal.GetAuditIdentifier()`
([AuthorizationExtensions](../api/dotnet/Serenity.Net.Core/Serenity/AuthorizationExtensions/GetAuditIdentifier.md))
returns: the `Actor` of the identity when there is one, else the user of the principal. The permissions and the page stay
those of the impersonated user. The capture log and the data audit log use the same identifier, so a custom behavior that
writes the audit fields should use it too. The soft delete of the delete handler (`DeleteUserId`, or `UpdateUserId` of a
row without a delete log) still writes the impersonated user in 10.9.0, which the next version fixes.

A request can't set these fields, and the values it sends for them are ignored. If you need this, e.g. to import old records, add
`[Insertable(true)]` or `[Updatable(true)]` to the property.

See the [Save Request Handler](save_request_handler.md) for how these fields are set in the `SetInternalFieldsAsync` phase.

## Capture Log (Audit Trail)

The [CaptureLogAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Data/CaptureLogAttribute.md) enables an audit trail: every insert/update/delete is recorded in a separate "capture log" table, including the user and the validity dates, so you can reconstruct the history of a record. The actual work is done by [CaptureLogBehavior](../api/dotnet/Serenity.Net.Services/Serenity.Services/CaptureLogBehavior.md), which writes the log entries through an `ICaptureLogHandler`.

Apply it to a row that has a corresponding log row implementing [ICaptureLogRow](../api/dotnet/Serenity.Net.Services/Serenity.Data/ICaptureLogRow.md):

```cs
[ConnectionKey("Northwind"), Module("Northwind"), TableName("Products")]
[CaptureLog(typeof(ProductLogRow))]
public sealed class ProductRow : Row<ProductRow.RowFields>, IIdRow, INameRow
{
    // ...
}
```

The log row must implement `ICaptureLogRow`, which provides the operation type, changing user, and validity date fields:

```cs
public interface ICaptureLogRow : IIdRow
{
    EnumField<CaptureOperationType> OperationTypeField { get; }
    Field ChangingUserIdField { get; }
    DateTimeField ValidFromField { get; }
    DateTimeField ValidUntilField { get; }
}
```

`CaptureOperationType` records whether the entry is an `Insert`, `Update`, `Before` (the old value before an update), or `Delete` operation.

## Localization

The translations of the data that users enter, e.g. the names of regions or categories, are kept either in the shared
`loc_DataTranslations` table of the database, for a row with `[SharedLocalization]` and `[Localizable(true)]` on the fields
to translate, or in a localization table of the row, for a row with
[LocalizationRowAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Data/LocalizationRowAttribute.md):

```cs
[LookupScript, SharedLocalization(LocalizeListByDefault = true)]
public sealed class RegionRow : Row<RegionRow.RowFields>, IIdRow, INameRow
{
    [Size(50), NotNull, NameProperty, Localizable(true)]
    public string? RegionDescription { get => fields.RegionDescription[this]; set => fields.RegionDescription[this] = value; }
    // ...
}
```

`SharedLocalizationBehavior` and [LocalizationBehavior](../api/dotnet/Serenity.Net.Services/Serenity.Services/LocalizationBehavior.md)
return the translations on retrieve, save them on save and remove them on delete. With `LocalizeListByDefault`, lists,
joined fields and lookups show the values in the language of the user. See [Data Localization](data-localization.md)
for both ways, the migration of the shared table, and the rows that your own code loads.

## Master-Detail

The [MasterDetailRelationAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Data.Mapping/MasterDetailRelationAttribute.md) declares a 1-N relation: the master row has a `List<DetailRow>` property, and the detail rows are inserted/updated/deleted when the master is saved. The [MasterDetailRelationBehavior](../api/dotnet/Serenity.Net.Services/Serenity.Services/MasterDetailRelationBehavior.md) implements this.

The pro-features `MeetingRow` uses it for its attendee list:

```cs
[DisplayText("Attendee List")]
[MasterDetailRelation(nameof(MeetingAttendeeRow.MeetingId),
    ColumnsType = typeof(Columns.MeetingAttendeeColumns)), MeetingAttendeeEditor]
public List<MeetingAttendeeRow>? AttendeeList { get => fields.AttendeeList[this]; set => fields.AttendeeList[this] = value; }
```

- `ForeignKey` (or the first argument) is the property name of the FK field in the detail table that matches the master's key.
- The detail table rows are saved through their own save handlers (the behavior resolves them via the [IDefaultHandlerFactory](../api/dotnet/Serenity.Net.Services/Serenity.Services/IDefaultHandlerFactory.md)).
- `ColumnsType`, `IncludeColumns`/`IncludeColumnNames`, `FilterField`/`FilterValue`, `CheckChangesOnUpdate`, and `ForceCascadeDelete` control which detail columns are loaded/saved and how deletes behave.

## Linking Set (Many-to-Many)

The [LinkingSetRelationAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Data.Mapping/LinkingSetRelationAttribute.md) declares a many-to-many relation backed by a link table. The field holds a list of item IDs (e.g. `List<int>`), and the [LinkingSetRelationBehavior](../api/dotnet/Serenity.Net.Services/Serenity.Services/LinkingSetRelationBehavior.md) syncs the link table when the parent is saved.

The Northwind `CustomerRow` uses it for its representatives:

```cs
[DisplayText("Representatives"), AsyncLookupEditor(typeof(EmployeeRow), Multiple = true), NotMapped]
[LinkingSetRelation(typeof(CustomerRepresentativesRow), "CustomerId", "EmployeeId")]
[MinSelectLevel(SelectLevel.Details), QuickFilter(CssClass = "hidden-xs")]
public List<int>? Representatives { get => fields.Representatives[this]; set => fields.Representatives[this] = value; }
```

- `rowType` — the link row type.
- `thisKey` — the field in the link row that references the parent's ID.
- `itemKey` — the field in the link row that holds the selected item IDs.
- `FilterField`/`FilterValue`, `PreserveOrder`, `HandleEqualityFilter`, and `ForceCascadeDelete` configure the relation.

An equality filter on the field finds the records that have one of the given items, and ignores deleted links. It needs the read
permission of the field, the read or service lookup permission of the link row, and the permission of its two ID fields. It doesn't
apply other rules of the link row, e.g. a tenant filter in its own list handler. If the links of a record are private, set
`HandleEqualityFilter = false`, and filter in your list handler.

## Unique Constraints

Serenity has two ways to declare a unique constraint, both checked before save:

### Per-field `[Unique]`

[UniqueAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Data.Mapping/UniqueAttribute.md) marks a single field as unique:

```cs
[DisplayText("Product Name"), Size(40), NotNull, Unique]
public string? ProductName { get => fields.ProductName[this]; set => fields.ProductName[this] = value; }
```

Options include `CheckBeforeSave`, `IgnoreDeleted`, `IgnoreNulls`, `ErrorMessage` and `DisableDefaultBehavior`.

### Row-level `[UniqueConstraint]`

[UniqueConstraintAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Data.Mapping/UniqueConstraintAttribute.md) declares a composite unique constraint across several fields:

```cs
[UniqueConstraint(nameof(FieldA), nameof(FieldB))]
public sealed class MyRow : Row<MyRow.RowFields>, IIdRow
{
    // ...
}
```

These are enforced by `UniqueFieldSaveBehavior` (field-level) and `UniqueConstraintSaveBehavior` (row-level) before the record is saved. Both derive from [BaseUniqueConstraintSaveBehavior](../api/dotnet/Serenity.Net.Services/Serenity.Services/BaseUniqueConstraintSaveBehavior.md), which contains the shared query building and validation logic with virtual hooks — override [BuildUniqueConstraintQuery](../api/dotnet/Serenity.Net.Services/Serenity.Services/BaseUniqueConstraintSaveBehavior/BuildUniqueConstraintQuery.md) in a derived behavior to customize how the pre-check query is built, for example to apply row-level (tenant/owner) scoping so the pre-check matches the actual database unique constraint. With `IgnoreDeleted`, an undelete is checked too, as another record may have the value by then: override `BuildUndeleteUniqueConstraintQuery` in the same way. To replace the default behavior entirely, set `DisableDefaultBehavior = true` on `[Unique]` / `[UniqueConstraint]` and register your own behavior.

> Unique constraint violations that reach the database are also converted to localized validation errors by the implicit `HumanizeSqlExceptionBehavior` — see [Localized SQL Constraint Violations](validation.md#localized-sql-constraint-violations).

## Updatable Extension

The [UpdatableExtensionAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Data.Mapping/UpdatableExtensionAttribute.md) lets you persist fields from a joined detail table. This is useful when a row has a one-to-one extension (e.g. `CustomerDetails`) whose fields are exposed on the row via a join. The [UpdatableExtensionBehavior](../api/dotnet/Serenity.Net.Services/Serenity.Services/UpdatableExtensionBehavior.md) implements this.

The Northwind `CustomerRow` has a full `CustomerDetails` extension:

```cs
[LeftJoin("cd", "CustomerDetails", "cd.[CustomerID] = T0.[CustomerID]",
    RowType = typeof(CustomerDetailsRow), TitlePrefix = "")]
[UpdatableExtension("cd", typeof(CustomerDetailsRow), CascadeDelete = true)]
public sealed class CustomerRow : Row<CustomerRow.RowFields>, IIdRow, INameRow
{
    // ...
}
```

- `alias` — the join alias in this row (must match the `[LeftJoin]`).
- `rowType` — the extension row type.
- `ThisKey`/`OtherKey` — override the key fields (defaults to the row's ID field).
- `FilterField`/`FilterValue` — used when the extension row has a discriminating field (e.g. an address type).
- `PresenceField`/`PresenceValue` — only insert the extension when a field equals a value.
- `CascadeDelete` — delete the extension record when the parent is deleted. A soft delete keeps it, so an undelete brings back the values.
- `ForceCascadeDelete` — delete the extension record also when the parent is soft deleted.

## Display Order

Rows that implement [IDisplayOrderRow](../api/dotnet/Serenity.Net.Services/Serenity.Data/IDisplayOrderRow.md) are automatically kept in order. The save/delete/undelete handlers call [DisplayOrderHelper](../api/dotnet/Serenity.Net.Services/Serenity.Data/DisplayOrderHelper.md) to assign and renumber the display order values.

```cs
public interface IDisplayOrderRow : IRow
{
    Int32Field DisplayOrderField { get; }
}
```

`DisplayOrderHelper.GetNextValue` returns the next order value for a table or group, and `ReorderValues` renumbers a group (optionally scoped by a filter). [DisplayOrderFilterHelper](../api/dotnet/Serenity.Net.Services/Serenity.Services/DisplayOrderFilterHelper.md) builds a filter that groups records by a parent ID and active state, so order values are maintained per group.

A record without a display order, or one that is saved without a new number while it moves to another group, goes to the end of its
group. Deleted records are not in the order.

`ReorderValues` (and its async overloads) normalizes values instead of leaving gaps:

- By default the whole group is renumbered to consecutive values starting from `1`, closing gaps left by removed records.
- With `preserveGaps: true`, only the records between the old and new positions are shifted and existing values (including gaps) are reused, updating fewer rows.
- When no record matches the given id (`changingIndex < 0`, e.g. the sentinel passed after a delete), the group is renumbered so the gap left by the removed row is closed instead of ignored.
- Reorders of fields with a unique display order constraint use per-record updates so the renumbering cannot violate the unique constraint mid-update.

## Parent Validation

The `ValidateParentBehavior` runs as part of the save lifecycle for rows implementing [IParentIdRow](../api/dotnet/Serenity.Net.Services/Serenity.Data/IParentIdRow.md). It checks that a referenced parent record is not marked as deleted before the child is saved.

```cs
public sealed class MyRow : Row<MyRow.RowFields>, IIdRow, IParentIdRow
{
    [ForeignKey(typeof(ParentRow), LeftJoin("p")), NotNull]
    public int? ParentId { get => fields.ParentId[this]; set => fields.ParentId[this] = value; }
    // ...
}
```

The parent is deleted when its row has a negative `IsActive` (`IIsActiveDeletedRow`), `IsDeleted` (`IIsDeletedRow`) or a delete date
(`IDeleteLogRow`).

## SQL Exception Humanization

[HumanizeSqlExceptionBehavior](../api/dotnet/Serenity.Net.Services/Serenity.Services.SqlErrors/HumanizeSqlExceptionBehavior.md) is an implicit save/delete/undelete behavior (registered automatically with the other built-in behaviors) that converts recognized database constraint violations — unique, foreign key, not null, primary key — into localized validation errors instead of leaking provider exceptions as server errors. It works for SQL Server, PostgreSQL, MySQL, Oracle, Firebird and SQLite through [ISqlErrorExtractor](../api/dotnet/Serenity.Net.Services/Serenity.Services.SqlErrors/ISqlErrorExtractor.md) / `DefaultSqlErrorExtractor`, without taking a direct dependency on any provider package. See [Localized SQL Constraint Violations](validation.md#localized-sql-constraint-violations) for details. Exception behaviors of your own run before this one, so they can throw another error for the same violation.

## See Also

- [Service Behaviors](behaviors.md)
- [Save Request Handler](save_request_handler.md)
- [List Request Handler](list_request_handler.md)
- [Delete Request Handler](delete_request_handler.md)
- [Rows & Fields](../framework/data-access/entities.md)
- [Field Flags](../framework/data-access/field-flags.md)
- [Mapping Attributes](../framework/data-access/mapping.md)
