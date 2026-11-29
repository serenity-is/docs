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

## Smaller Fixes

- **Adding an agenda type in place.** The *Item Type* editor of a meeting agenda checked a permission literally named
  `PermissionKeys.Management`, so only users with every permission could add an agenda type from it. It checks the
  management permission of the meeting module now, like the meeting type editor.
