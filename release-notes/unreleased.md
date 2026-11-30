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
events, sessions and invitations), `cfg_*` (database settings), `exc_*` (exception log), `job_*` (background jobs),
`loc_*` (data translations) and `mail_*` (email queue).

If you browse one of them in Data Explorer, set `UseDefaultExcludeTables` to false for its connection and list what to
hide in `ExcludeTablesRegex`; for a SQL dataset that reads one, turn the default protect rules of its connection off and
copy the ones to keep into its `Protect` rules.

### Upgrading

Nothing is needed for the page itself, as it comes with the `Serenity.Pro.DataExplorer` package. A page or a grid of
your own that derives from `DataExplorerGrid`, or uses `DataTableEditor` or `DataConnectionEditor`, keeps working, but
they are deprecated; `DataExplorerTableGrid` shows the rows of one table.

## Smaller Fixes

- **Adding an agenda type in place.** The *Item Type* editor of a meeting agenda checked a permission literally named
  `PermissionKeys.Management`, so only users with every permission could add an agenda type from it. It checks the
  management permission of the meeting module now, like the meeting type editor.
- **Paging a view in Data Explorer.** The rows of a table without an identity or a primary key, e.g. a view, were in
  no defined order, so a row could show on two pages or none. They are ordered by their first column now.
