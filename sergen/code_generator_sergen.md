# Code Generator (Sergen)

Sergen reads its settings from a `sergen.json` file in the project directory. The Serene and StartSharp templates ship one,
and it is optional: a project without one is generated with the defaults. `sergen generate` also saves the options of the
tables it generated to its `Connections` array, unless `SaveGeneratedTables` is `false`.

New projects record their template selections in `UpgradeInfo.Features`. For example, `"DemoModules"` records that
sample modules were selected; an empty string records that they were not. The upgrader uses this to retain those choices.

The commands themselves are described in [Sergen Commands](sergen_commands.md).

```json
{
  "Extends": "defaults@10.8.0",
  "RootNamespace": "MyApp",
  "DeclareJoinConstants": true,
  "FileScopedNamespaces": true,
  "EndOfLine": "lf"
}
```

## Extends

`Extends` applies a set of defaults before the settings of the file, like the `extends` property of `tsconfig.json`. The
values in the file override the ones it extends, and an extended file may extend another one.

- `"defaults@6.6.0"`, `"defaults@9.0.0"` and `"defaults@10.8.0"` apply the defaults introduced in that Serenity version.
  The templates select `defaults@10.8.0`, which turns on `DeclareJoinConstants`, `FileScopedNamespaces`,
  `ForeignFieldSelection: NameOnly`, `OmitDefaultSchema`, `ServerTypings:TextsMode: Remaining` and the other settings they
  use.
- The path of another `sergen.json`, e.g. a file in the solution directory that many projects share.

## Common Settings

| Setting | Meaning |
| --- | --- |
| `RootNamespace` | The namespace of the generated code and of the project's own types. It is recommended to set it; otherwise it is read from the project, or derived from its file name without the `.Web` suffix. |
| `DeclareJoinConstants` | Declares and uses `jFKTable` constants for the join expressions of a row. |
| `EnableGenerateFields` | Uses `[GenerateFields]` on rows, so a source generator writes their fields (Serenity.Pro.Coder). |
| `EnableGenerateInterface` | Uses `[GenerateInterface]` on handlers, so a source generator writes their interfaces. Defaults to the value of `EnableGenerateFields`. |
| `EnableRowTemplates` | Generates `RowTemplate` classes (Serenity.Pro.Coder). Has no effect when `EnableGenerateFields` is on, which is preferred. |
| `FileScopedNamespaces` | Prefers file scoped namespaces in the generated code. |
| `EndOfLine` | `lf` or `crlf`. The default depends on the platform, and `lf` is recommended for a project that builds on several platforms. |
| `ParseGlobalUsings` | Parses the global usings of the project, `true` by default. |
| `IncludeGlobalUsings` | Global usings to assume as present, even if they are not parsed from the project. |
| `OmitDefaultSchema` | Omits the default schema, e.g. `dbo`, from the field expressions in `Row.cs`. It is `true` by default for MySQL, where a schema is a database name. |
| `SaveGeneratedTables` | Saves the options of the generated tables, e.g. their module, identifier and permission key, to the `Connections` array (default `true`; the version defaults of the templates set it to `false`). |
| `AppSettingFiles` | The `appsettings` files to read the connections from, in order. Default is `appsettings.json` and `appsettings.machine.json`. |

## Foreign Fields

By default, Sergen examines the table foreign keys, and when it generates a row class, it brings the view fields of the
referenced tables into that row, e.g. `CustomerContactName` for a `CustomerID` field. `ForeignFieldSelection` sets how many of
them are generated:

| Value | Meaning |
| --- | --- |
| `All` | All the foreign view fields, except the ones `RemoveForeignFields` names (default). |
| `NameOnly` | Only the name field of the referenced row, e.g. `CustomerName`, plus the ones `IncludeForeignFields` names. |
| `None` | None of them, except the ones `IncludeForeignFields` names. |

`IncludeForeignFields` adds fields to the ones the selection brings, which is useful with `NameOnly` and `None`.

Sergen leaves out columns that look like secrets, e.g. `PasswordHash`, `SecretKey` or `ApiKey`. Otherwise the list of
another table would return them. Name such a column in `IncludeForeignFields` if you need it.
`RemoveForeignFields` takes fields out, e.g. the logging fields of a foreign table, which are rarely useful in another row:

```json
{
  "RemoveForeignFields": ["InsertUserId", "UpdateUserId", "InsertDate", "UpdateDate"]
}
```

Note that this doesn't remove these fields from the table row itself, it only removes these view fields from the foreign
joins.

## BaseRowClasses

If you are using some base row class, e.g. something like `LoggingRow` in Serene, you might want Sergen to generate your rows
deriving from these base classes.

For this to work, list your base classes, and the fields they have:

```json
{
  "BaseRowClasses": [{
    "ClassName": "MyApp.Administration.LoggingRow",
    "Fields": ["InsertUserId", "UpdateUserId", "InsertDate", "UpdateDate"]
  }]
}
```

If Sergen determines that a table has all the fields listed in the `Fields` array, it will set its base class as `ClassName`,
and will not generate these fields explicitly in the row, as they are already defined in the base row class.

It is possible to define more than one base row class. Sergen will choose the base row class with the most matching fields,
if a row's fields match more than one base class.

## Connections

Sergen reads the connections from the `Data` section of the `appsettings` files (see
[SQL Connections](../framework/data-access/sql-connections.md)). The `Connections` array is only needed for a connection
string that is not there, e.g. one only the code generator should use, with its `Key`, `ConnectionString`, `ProviderName`
and `Dialect`.

`Connections` also keeps the options of the tables that were generated, e.g. their module, identifier and permission key,
which are the defaults of the next run for those tables. `sergen generate` adds them there, unless `SaveGeneratedTables` is
`false`.

The provider of another database than SQL Server is loaded from the packages of the project, see
[Database Providers](sergen_commands.md#database-providers).

## Client Types, View Paths and Server Typings

The `clienttypes`, `mvc` and `servertypings` commands have a section of their own, which mostly overrides where their output
goes and whether the source generators of Serenity.Pro.Coder write it instead:

| Section | Settings |
| --- | --- |
| `ClientTypes` | `OutDir`, `SourceGenerator` (set `false` to disable the source generator). |
| `MVC` | `OutDir`, `AsNamespace` (writes the `MVC` and `ESM` classes in a `{RootNamespace}.MVC` namespace, to avoid a clash with a referenced project), `SearchViewPaths` (default `Modules` and `Views`), `StripViewPaths`, `TextKeys`, `TextKeysAlias`, `ESMAlias`, `InternalAccess`, `SourceGenerator`. |
| `ServerTypings` | `Assemblies` (only when the output of the project can't be determined), `OutDir`, `LocalTexts`, `TextsMode` (`Compat`, or `Remaining` for the texts of the modules), `ModuleReExports`, `PreferRelativePaths`, `SourceGenerator`. |
| `TSBuild` | `EntryPoints`, `SourceGenerator`. |

## Custom Templates

`CustomTemplates` is the folder of your own [Scriban](https://scriban.github.io/) templates, relative to the project
directory. A file named `<TemplateKey>.scriban` in it, e.g. `Row.scriban`, replaces the template of Sergen with that key; the
keys and the templates they generate are listed at
<https://github.com/serenity-is/Serenity/tree/master/src/codegenerator/Templates>.

- `CustomGenerate` maps the key of a template to the relative path of the file it generates, for a template of your own
  (with `C`, or `--what C`), which the keys above don't generate. The path may have the placeholders `{0}` for the class
  name, `{1}` for the module, `{2}` and `{3}` for the folders of the generated files and the typings, and `{4}` for the
  project directory.
- `CustomSettings` is passed to the templates as `CustomSettings.<Name>`, so a template can have settings of its own.

Custom templates are generated with the `C` (custom) option of `sergen generate`, or with `--what C`.
