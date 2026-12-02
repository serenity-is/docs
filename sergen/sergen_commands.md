# Serenity Code Generator

Serenity has code  generator what generates row, form, grid, page, services, client typings and server typings. It's already installed in Serene and StartSharp templates. 

[Sergen on Nuget.org](https://www.nuget.org/packages/sergen/)

## Installation:
---
```sh 
$ dotnet tool install sergen
```

## Usage
---

Ensure your console working directory is in your web project.

```sh
$ cd /projects/Serene/Serene.Core/
$ dotnet sergen
Serenity Code Generator 5.0.7.0

Usage: sergen [command]

Commands:
    g[enerate]        Launches table code generator
    r[estore]         Restores content, e.g. scripts, fonts and css from .nupkg

    c[lienttypes]     Imports editor, formatter types from TypeScript to CS
    m[vc]             Generates intellisense helpers for view locations
    s[ervertypings]   Imports row, form, service types from CS to TypeScript
    te[xtkeys]        Writes the constants of the local text keys (TextKeys.g.cs)
    t[ransform]       Runs clienttypes, mvc and servertypings commands at once
```

### Restoring contents for serenity
---

Serenity distribute contents from nuget packages, but it's needs restore operation for effect your project. For example, lets say Serenity.Scripts has new content and bug fixes in typescript code, when you update `Serenity.Scripts` nuget package on your project, you still seeing the previous contents. After sergen restore operation your contents are updated and you can access latest content.  

```sh
$ dotnet sergen restore
  Determining projects to restore...
  Restored /projects/Serene/Serene.Core/Serene.Core.csproj (in 39.92 sec).
Processing: Mapster
Processing: StackExchange.Exceptional.AspNetCore
Processing: Serenity.FluentMigrator.Runner
Processing: Serenity.Scripts
Processing: Serenity.Web
Processing: Serenity.Web.Assets
Restoring: wwwroot/fonts/glyphicons-halflings-regular.svg
Processing: StackExchange.Exceptional.Shared
Processing: Serenity.Core
Processing: Serenity.Data
Processing: Serenity.Data.Entity
Processing: Serenity.Services
Processing: jQuery
Processing: jQuery.UI.Combined
Processing: jQuery.Validation
Processing: bootstrap
Restoring: wwwroot/fonts/glyphicons-halflings-regular.svg
Processing: toastr
Processing: Select2.js
```

### Generating ClientTypes
---

Client Types are attributes what used in server side as definition, like editors, formatters etc. For example, when you create a custom editor, it's must registered as editor with `@Serenity.Decorators.registerEditor()` . Then `sergen` is collects that "editors" from your `.ts` files. It's creates attribute `.cs` files. This attributes are used on properties in `SampleForm.cs` or `SampleRow.cs` files mostly.

```sh
$ dotnet sergen clienttypes
Transforming ClientTypes at: /projects/Serene/Serene.Core/Imports/ClientTypes
```

### Generating ServerTypings
---

Server Types are codes what generated on client side. It's will include grid columns, forms, rows, services, enums, permissions, request objects and response objects etc. For example, when you create a `enum` at c# and then add `ScriptInclude` attribute on it, `sergen` generates this `enum` for `typescript`.

```sh
$ dotnet sergen servertypings
Transforming ServerTypings at: /projects/Serene/Serene.Core/Imports/ServerTypings
```

The generated local texts follow the `ServerTypings:TextsMode` option of `sergen.json`: `Compat` (the default) keeps
`ServerTypes/Texts.ts` re-exporting every text, while `Remaining` generates the texts in the files of their modules (one file
per `[NestedLocalTexts]` class, plus a `<Module>DbTexts` file for each module), and leaves only the keys that no other file
covers in `Texts.ts`. `Remaining` lets the bundler put the texts into the chunks of the pages that use them; the
`defaults@10.8.0` package of the templates selects it.

### Generating Text Key Constants
---

The `textkeys` command (alias `te`) writes `TextKeys.g.cs`, a constant for each local text key of the project, so the code
references keys without string literals:

```sh
$ dotnet sergen textkeys
Transforming TextKeys at: /projects/Serene/Serene.Core/Imports/MVC
```

It is a part of the `mvc` command, which runs before the build, and the source generators of Pro.Coder write the file while
the project builds. In that case the command reports that the file is generated on build and does nothing, unless it is run
with `--force`. The generated files also add the `global using TextKeys = ...` (and `ESM`) aliases, so the project file does
not need them.

### Generates intellisense helpers for view locations
---

Sergen can create helpers for "view file" paths. Serenity uses `*.cshtml` files under module directory. So when you want to use it from controller, you need to write full path instead of mvc convension. This helpers are for make easy to access your cshtml path with intellisense. 

```sh
$ dotnet sergen mvc
Transforming MVC at: /projects/Serene/Serene.Core/Imports/MVC
```

### Transform
---

Transform is shortcut for run all typings commands at once.

```sh
$ dotnet sergen transform
Transforming MVC at: /projects/Serene/Serene.Core/Imports/MVC
Transforming ClientTypes at: /projects/Serene/Serene.Core/Imports/ClientTypes
Transforming ServerTypings at: /projects/Serene/Serene.Core/Imports/ServerTypings
```

### Generate
---
This command is generate code from selected database table. Follow requests. 

```sh
$ dotnet sergen generate
=== Table Code Generation ===

Available Connections:
Default
Northwind

Enter a Connection: ('!' to abort)
Northwind

Available Tables:
...
dbo.Categories
dbo.Customers
dbo.Orders
dbo.Products
dbo.Region
dbo.Shippers
dbo.Suppliers
dbo.Territories
dbo.VersionInfo

Enter a Table: ('!' to abort)
dbo.Region

Enter a Module name for table: ('!' to abort)
Northwind

Enter a class Identifier for table: ('!' to abort)
RegionSample

Enter a Permission Key for table: ('!' to abort)
Northwind:RegionSampleRole

Choose What to Generate (R:Row, S:Repo+Svc, U=UI, C=Custom)
RSUC
```

> Module and identifier names are validated. Module names must be valid namespace names (letters, digits, `_` and dots), and dots are treated as namespace separators: they are converted to `/` for URL and file path generation (e.g. a module named `Northwind.Samples` generates files under `Modules/Northwind/Samples` with the route `Northwind/Samples`).

Generated files are listed below:

```
/projects/Serene/Serene.Core/Modules/Northwind/NorthwindNavigation.cs
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleColumns.cs
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleDialog.ts
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleEndpoint.cs
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleForm.cs
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleGrid.ts
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleIndex.cshtml
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSamplePage.cs
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleRepository.cs
/projects/Serene/Serene.Core/Modules/Northwind/RegionSample/RegionSampleRow.cs
```
### Non-Interactive Generate (CI)
---

`sergen generate` can also run without any prompts, so it can be used in CI or in scripts. Add `--no-interactive` (aliases `--ni`, `--noninteractive`):

- Values with a default fall back to it.
- Values without one become required: `--table`, and `--connection-key` when the project defines several connections. A missing switch fails with a message naming it, instead of waiting for input.

```sh
$ dotnet sergen generate --no-interactive --table dbo.Region --module Northwind --identifier RegionSample --what RSUC
```

Existing files whose content would change are handled by the `--overwrite[:mode]` switch:

| Mode | Behavior |
| --- | --- |
| `yes` (default for a bare switch) | Replace the file, keeping a `*.bak` copy |
| `no` | Fail with exit code `13` (`OverwriteRefused`) |
| `skip` | Leave the file as it is and continue |
| `force` | Replace the file, without a backup |

Aliases: `y` / `yes` / `true` / `backup` for `yes`, `n` / `no` / `false` for `no`, `s` / `skip` for `skip`, `f` / `force` / `overwrite` for `force`.

Without the switch `sergen` stays interactive. In non-interactive mode it defaults to failing rather than silently discarding hand edits:

```sh
$ dotnet sergen generate --ni --table dbo.Region --overwrite:skip
```

A refused overwrite returns exit code `13`, so a script can tell it apart from other failures. `--help` can be combined with a command, and `dotnet sergen generate --help` documents all the switches for the generator.

### Database Providers
---

`sergen` has only the SQL Server provider (`Microsoft.Data.SqlClient`). For a connection to another database, `generate` loads
the provider from the project, so the project must reference it, as an application that uses the database already does:

| Provider name of the connection | Package |
| --- | --- |
| `Microsoft.Data.Sqlite` | `Microsoft.Data.Sqlite` |
| `Npgsql` | `Npgsql` |
| `MySqlConnector` | `MySqlConnector` |
| `MySql.Data.MySqlClient` | `MySqlConnector`, or `MySql.Data` |
| `FirebirdSql.Data.FirebirdClient` | `FirebirdSql.Data.FirebirdClient` |
| `Oracle.ManagedDataAccess.Client` | `Oracle.ManagedDataAccess.Core` |

It looks for the provider in the build output of the project, and then in its packages, e.g. when the project is not built or
is a class library. If it is in neither, `sergen` restores the packages of the project and tries again:

```sh
$ dotnet sergen generate
The database provider Npgsql is not found in the project, restoring its packages...
```

If the provider is still not found, or can't be loaded, the command tells what to do and fails with exit code `15`
(`DbProviderNotFound`).

A project that is not built can be used, but the foreign keys to its existing rows use table names instead of row types, so
build it first if its tables have any.

## Generated On Build

When a project uses the Pro.Coder source generators, they already produce the client types (`mvc`, `clienttypes`) and the
view paths during the build, so running those commands would write duplicates of them. In that case `sergen` refuses with
the **exit code `14`** (`GeneratedOnBuild`) and tells you to use `dotnet build` instead:

```sh
$ dotnet sergen mvc
# The source generators of Pro.Coder generate the client types and view paths of this project while it builds ...
$ echo $?
14
```

The `servertypings` command can still be run (e.g. from a CI script that wants its output), and `--force` overrides the
refusal for the others.

## Version Mismatch

A `sergen` tool that is a different version than the project's `Serenity.Net.Web` package generates code from a different
framework version, which is hard to spot. When it runs as `dotnet sergen`, sergen warns about it:

- `This is Sergen {0}, but the project uses Serenity.Net.Web {1} ...` — update the version in
  `.config/dotnet-tools.json` and run `dotnet tool restore`, or run `sergen doctor` for details.
- `This project runs sergen as '{0}' but this one is '{1}' ...` — the project has its own sergen location, which may be a
  different version.
