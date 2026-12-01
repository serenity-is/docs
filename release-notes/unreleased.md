# Unreleased

These notes collect the changes since 10.10.0 until the next release.

## Translating Data Without a Table for Each Entity

Serenity could translate the data that users enter only through a localization table for each entity, e.g.
`ProductLang` next to `Products`, with a row class that repeats the fields of the entity. That is a lot of ceremony for
the many small tables that only have a name, like types, categories, regions or roles, so few applications translated
them.

A row can now keep its translations in one shared table of its database instead:

```cs
[LookupScript, SharedLocalization(LocalizeListByDefault = true)]
public sealed class RegionRow : Row<RegionRow.RowFields>, IIdRow, INameRow
{
    [Size(50), NotNull, NameProperty, Localizable(true)]
    public string? RegionDescription { get => fields.RegionDescription[this]; set => fields.RegionDescription[this] = value; }
    // ...
}
```

`[SharedLocalization]` opts the row in, and `[Localizable(true)]` marks the fields to translate. There is nothing else to
write: the entity dialog gets its localization tab, the translations are saved, loaded and deleted with the record, and
the values are shown in the language of the user.

![The region editor of a territory in Turkish, with the translated name of a region](img/unreleased/data-translations-region-lookup.png)

The translations are kept in `loc_DataTranslations`, one row per record, field and language. The ID of a record is kept
in a column of its type, so the translations of rows with integer, GUID or string IDs are compared without converting
them, and one unique index guards against duplicates on every database. See [Data Localization](../services/data-localization.md)
for the details.

`[LocalizationRow]` keeps working as before; Northwind's products and categories still use it.

### In Lists, Joined Columns and Lookups

With `LocalizeListByDefault`, a localized field shows the translation in the language of the user, or in one of its
fallback languages, e.g. `de-DE` and then `de`, or else its original value:

- **Lists** take the translations in the SQL query, so sorting, filtering and the quick search work on the translated
  values. `ListRequest.Localize` still asks for a language, or for the original values with an empty string.
- **Joined columns** are translated too: a field whose `[Origin]` is a localized field of a joined row, e.g. the region
  of a territory, or the category of a product. This now works for rows with `[LocalizationRow]` as well, which only
  translated their own fields before.
- **Lookups** of such rows are generated and cached for each language, for both `[SharedLocalization]` and
  `[LocalizationRow]`, so lookup editors show the translated names. Northwind's category lookup is one of them.

Code that finds a lookup item by its name would not find it in another language, so leave `LocalizeListByDefault` off
for such a row. Its lists and lookups then keep the original values, and a list can still ask for the translations.

Rows that your own services load with `connection.List` are not translated on their own.
`DataTranslationStore.ApplyTranslations(connection, rows, DataTranslationLanguages.Current(localTextRegistry))` translates
them with one query, and `LocalizationRowTranslations.Apply` does the same for rows with a localization table.

### Translated in StartSharp

StartSharp translates the names of the roles, regions, meeting types, agenda types and business units this way. The
Roles page has a *Translations* field in its dialog, with an input for each language, as it doesn't use an entity
dialog. A dialog of your own can use the same field, `createDataTranslationsField` of Pro.Extensions. The Roles page now
loads the role it edits or clones, instead of taking the name from the list, which may be translated.

### Upgrading

The regions of the Northwind sample and the meeting types, agenda types and business units of the Meeting module now
have `[SharedLocalization]`, so an application that uses one of them needs the shared table, even if it doesn't translate
anything. In `DataMigrations.cs`, after the line that sets `options.Tags`, add:

```cs
if (DataTranslationsMigration.IsNeededIn(databaseKey, typeSource, sqlConnections))
    options.Tags = [.. options.Tags, DataTranslationsMigration.Tag];
```

The table is created in each database that such a row is in, through the connection key fallbacks, the next time the
application starts. Without it, the lists of those rows fail with a missing `loc_DataTranslations` table.

To translate a row of your own:

1. Add `[SharedLocalization(LocalizeListByDefault = true)]` to the row and `[Localizable(true)]` to its fields to
   translate. The line above creates the table in its database too.
2. A custom page that edits the row, rather than an entity dialog, should load the record with `Retrieve` and
   `IncludeColumns: ["Localizations"]` before editing it, as its list now returns translated values, which would be
   saved as the originals otherwise.

To translate the role names like StartSharp does, add the attributes to `RoleRow.cs` and its `RoleName` from the
template, and take `RolePage.ts`, which loads the styles of the *Translations* field.

## A New Data Explorer

The Data Explorer of StartSharp was a grid with a connection and a table picker in its toolbar. It is rebuilt as a
database browser: the connections are a tree of their tables and views on the left, with a search, and the tables open
in tabs on the right.

![Data Explorer with the Orders table open, its customer and employee columns as links](img/unreleased/data-explorer.png)

- **Data** shows the rows with sorting, paging, a quick search and a filter for each column. A value of a foreign key is
  a link that opens the row it refers to in the tab of the other table, e.g. the customer of an order.
- **Columns** lists the SQL type, size, nullability and keys of each column.
- **Relationships** lists the foreign keys of the table and the ones of the other tables that refer to it, each with a
  button that opens the other table.

The table and its filter are kept in the hash of the URL, e.g. `#table/Northwind/dbo.Orders?CustomerID=ALFKI`, so the
Back button of the browser goes back to the table that a link came from, and a URL opens a table directly. **Export
CSV** writes the rows that match the filters, in their order and with the visible columns. A tab has a menu, like the
tabs of an editor, that closes it, the others, the ones to its right or all of them.

The page stays read-only, and it runs no SQL of its own; for queries, the SQL datasets of Dashboards check the tables and
columns a query uses. The columns and the relationships need no other permission than `Administration:DataExplorer`, as
only the tables that the settings of a connection allow are named: a foreign key to or from another table is left out,
and its values are not links. See [Data Explorer](../startsharp/features/data-explorer.md) for the settings.

### More Tables Are Hidden by Default

Data Explorer hides the internal and sensitive tables of the application by default, and the SQL data sources of
Dashboards protect the same ones. The tables that were added in the last versions are now among them: `acc_*` (account
events, sessions and invitations), `aud_*` (audit log), `cfg_*` (database settings), `exc_*` (exception log), `job_*`
(background jobs), `loc_*` (data translations) and `mail_*` (email queue).

If you browse one of them in Data Explorer, set `UseDefaultExcludeTables` to false for its connection and list what to
hide in `ExcludeTablesRegex`; for a SQL dataset that reads one, turn the default protect rules of its connection off and
copy the ones to keep into its `Protect` rules.

### Upgrading

Nothing is needed for the page itself, as it comes with the `Serenity.Pro.DataExplorer` package. A page or a grid of
your own that derives from `DataExplorerGrid`, or uses `DataTableEditor` or `DataConnectionEditor`, keeps working, but
they are deprecated; `DataExplorerTableGrid` shows the rows of one table.

## Widgets That Initialize After Their Constructors

A grid or a dialog did all its work in its constructor, which had two costs: the base constructor called the overrides
of a subclass before the fields of the subclass had their values, and it couldn't wait, so columns, forms and lookups
that were not loaded yet were loaded with a blocking request, which froze the page.

A widget class can now defer its initialization:

```ts
export class ProOrderGrid extends OrderGrid {
    protected override async deferredInit() {
        await super.deferredInit();
        // what the constructor did, with the fields and the columns there
    }
}
```

Its constructor only takes the props and the element, and the rest runs in `deferredInit()` once all the constructors
are done, where it can wait. Grids and dialogs load their columns or form asynchronously, and the lookup editors of a
dialog that defers load their lookups asynchronously too. Opening a dialog doesn't change, as `loadByIdAndOpenDialog`
and the others wait for it.

`init()` still returns the widget at once, with its toolbar and view there, and `initAsync()` resolves when it is fully
initialized, for the code that needs e.g. its quick filters:

```ts
const orderGrid = await gridPageInit(ProOrderGrid).initAsync();
orderGrid.set_shippingState(1);
```

A class that defers without overriding it says so with `Attributes.deferInit()`. `true` is inherited, and so is
`Attributes.deferInit(false)`, which marks a class whose constructor needs the old way. The framework classes support
both, with `Attributes.deferInit("optional")`, which is not inherited, so their subclasses written before keep working as they did.
An application whose widgets are written this way turns it on for every class that doesn't say otherwise, in its script
init:

```ts
Widget.defaultDeferInit = true;
```

The Serene and StartSharp templates turn it on, in `ScriptInit.ts` and `script-init/deferinit-init.ts`, and run
their tests that way, with `deferInit: true` in their `vitest.config.ts`. The tests of the feature packages run that
way by default too; `SERENITY_DEFER_INIT=0 npx vitest run` runs them with the widgets initializing in their
constructors, and `SERENITY_DEFER_INIT=1` runs the tests of any project deferred. See [Deferred Initialization](../widgets/deferred_initialization.md).

### Upgrading

- `deferRender()` is removed. A widget that overrode it to return true has `Attributes.deferInit()` instead.
- `useAsync()` is deprecated; replace the override with `Attributes.deferInit()`. Serene's language grid does.
- A widget class that has a method named `deferredInit` or `deferInit` of its own gets an error when it is created;
  rename the method.

## An Audit Log for the Whole Application (StartSharp)

The data audit log could tell what changed in a record, and the account event log who signed in, but they were two
tables, two pages, and neither could show the history of a record where it was needed. They are one audit log now: the
inserts, updates and deletes of the records, with the old and new values of their fields, and the events of the
accounts, in the `aud_Events` and `aud_Changes` tables.

![The Audit Log page](img/unreleased/audit-log.png)

The Audit Log page lists them with a chart of the activity, filters by person, action, record and period, the failures
and security events only, and a CSV export. An event shows the changes of its fields, who did it and from where, and
links to the events of the same request and the record itself.

A value of a foreign key keeps the name of the record it referred to then, e.g. *Federal Shipping* for a shipper, so
the history still reads well after the record is renamed or deleted. The names are read after the save commits, so
that their queries don't hold the locks of the transaction. The lines of an order are changes of the order's event,
with the name of the line, or its type and ID, e.g. *Order Detail 35 · Quantity*.

### The History of a Record

The dialog of a logged row has a History tab:

![The History tab of an order](img/unreleased/audit-log-history.png)

It shows the history to the users who can read the row, or, with the new `[HistoryPermission]` attribute, to the ones
with another permission, e.g. the managers. The record must be one the user can retrieve, so the rules of the row, e.g.
of the tenants, apply to its history too.

### Which Records and Fields

`[DataAuditLog]` still opts a row in. The `AuditLog:DataAudit` settings can turn it around:

```json
"AuditLog": { "DataAudit": { "Mode": "OptOut", "Exclude": [ "Northwind.Region" ] } }
```

`OptOut` logs every row with an ID but the ones with `[DataAuditLog(false)]`, which the logs, queues and sessions of
the Pro features have, and `Include` and `Exclude` change it for some rows by entity type or table name. A field can
opt out with `[Audited(false)]`, or be logged as changed without its values with `[Audited(KeepValues = false)]`.

### Upgrading

- The account events are written to the audit log; the *Audit log import* background job imports the events of
  `acc_Events` and of the old `DataAuditLog` table, and keeps the tables.
- `DataAuditLogBehavior` doesn't write while the audit log is registered, and StartSharp's navigation has the Audit Log
  page instead of the Data Audit Log page.
- The `Administration:AuditLog` permission sees the whole log, and only a super admin can grant it.

See [Audit Log](../startsharp/features/data-audit-log.md).

## Tabs and Buttons for Any Dialog

The History tab is a *dialog addon*: a feature can add tabs, toolbar buttons and menu items to the dialogs of entities
it doesn't own. A provider on the server gives the addons of an entity type for the user, and the client adds them to
every entity dialog:

```cs
yield return new DialogAddon
{
    Key = "SalesDashboard",
    Placement = DialogAddonPlacements.Button,
    Title = "Sales",
    Url = "~/Dashboards/customer-sales?f.Customer={CustomerID}"
};
```

A placeholder like `{CustomerID}` is filled from the record as it is edited, and the button is hidden until it has a
value. See [Dialog Addons](../dialogs/dialog-addons.md).

Two building blocks came with them: `BaseDialog.onAfterInit`, raised when any dialog is initialized, and
[entity links](../framework/entity-links.md), which open a record of any type from its type and ID, as the audit log
does, through providers that an application can add.

## Sensitive Tables Declared by Their Modules

Data Explorer and the SQL data sources of the dashboards kept their own lists of the tables to leave alone, which each
new module had to be added to. A module declares its tables itself now:

```cs
[assembly: SensitiveTables("acc_*", "aud_*", "mail_*")]

[SensitiveTable]
public sealed class ApiKeyRow : Row<ApiKeyRow.RowFields>, IIdRow
```

and both ask `ISensitiveTableRegistry`. See [Sensitive Tables](../framework/data-access/sensitive-tables.md).

## Shared Button Texts

The *Save*, *Refresh*, *Discard changes*, *Clear filters*, *More actions* and similar buttons of the pages were each
translated by every page. They are shared texts under `Controls.Buttons.` now (`ButtonTexts`), and the pages of the Pro
features use them, with their translations moved over.

## Smaller Fixes

- **Adding an agenda type in place.** The *Item Type* editor of a meeting agenda checked a permission literally named
  `PermissionKeys.Management`, so only users with every permission could add an agenda type from it. It checks the
  management permission of the meeting module now, like the meeting type editor.
- **Paging a view in Data Explorer.** The rows of a table without an identity or a primary key, e.g. a view, were in
  no defined order, so a row could show on two pages or none. They are ordered by their first column now.
- **Discarding the changes of a group of settings.** The Settings page has a *Discard changes* button, which puts the
  form back to the saved settings.
- **The bulk edit preview of the orders** shows a row per changed field of an order, the old value struck through and
  the new one highlighted, as the History tab does, instead of all the changes in one line.
- **The check box column of the grids** is 32px wide, as the check boxes are larger since they look like the ones of
  the forms, and the check box of its header is no longer cut off on its right.
- **JSON fields in the audit log.** The data audit log kept a value of a `JsonField` as the name of its type; the audit
  log keeps its JSON.
