# Exporting Lists

Any List service can return its records as an Excel or CSV file instead of JSON. The List action runs as it is: the
same request, handler, filters and permissions. So the file has the records that the grid shows. This is the
`ListExportFilter` of Serenity.Extensions. The export dialog of StartSharp uses it, see
[Grid Export Dialog](../startsharp/features/grid-export-dialog.md).

## Turning It On

New projects add the filter in `Startup.cs`:

```csharp
services.AddListExport();
```

It registers the filter for all actions, with the Excel and CSV exporters. A List call without the export header is
not affected.

## Asking for a File

A list request asks for a file with the `X-Serenity-Export` header. Its value is written like a query string:

| Option | Description |
| --- | --- |
| `format` | `xlsx` or `csv`, or `info`, see [Counts and Limits](#counts-and-limits). |
| `columns` | The key of the columns script of the list, e.g. `Northwind.Order`. Its columns type gives the titles, formats and types. Optional for `info`. |
| `fileName` | The name of the file, without its extension. By default it is the last part of the columns key and the time. |
| `header` | `false` for a CSV file without the line of the titles. |
| `timeZone` | The time zone of the user, e.g. `Europe/Istanbul`, for the UTC dates of an Excel file. Optional. The `TimeZone` of the request is used without it. See [Reporting](../services/reporting.md#data-only-reports-excel--csv). |

```ts
const response = await fetch(resolveServiceUrl("Northwind/Order/List"), {
    method: "POST",
    headers: {
        "Content-Type": "application/json",
        "X-Serenity-Export": "format=xlsx&columns=Northwind.Order&fileName=Orders"
    },
    body: JSON.stringify({
        EqualityFilter: { ShipCountry: "Germany" },
        Sort: ["OrderDate DESC"],
        ExportColumns: ["OrderID", "CustomerCompanyName", "OrderDate"]
    })
});
```

The columns of the file are the `ExportColumns` of the request, in their order, or all the readable columns of the
columns type when it has none. The filter adds them to `IncludeColumns` and removes them from `ExcludeColumns`, so a
column that the list doesn't read by default can still have its values.

The filter keeps `Skip` and a positive `Take` within the export limit. To export all matching records, send `Skip: 0`
and `Take: 0`.

The call is refused before the List runs when:

- the user lacks the permission of the columns script,
- a requested column is not in the columns type or the user lacks its read permission,
- the columns type is based on another table than the one the List returns. A columns type without `[BasedOnRow]`,
  or an action that doesn't return a `ListResponse<TRow>`, is not checked.

An error of the List itself, e.g. a validation error, comes back as the usual JSON error.

## Limits and Permissions

The `ListExport` section of `appsettings.json` has the options:

```json
"ListExport": {
    "Enabled": true,
    "MaxRows": 100000,
    "Permission": "Administration:Export"
}
```

- `Enabled` turns exports off for all lists.
- `MaxRows` is the most rows a file can have, 100,000 by default. A larger export is refused, not cut. Zero or less
  is no limit.
- `Permission` is a permission that every export requires, on top of the ones of the List and of the columns. None by
  default.

An endpoint or an action can set a limit, add a permission or disable export with `[ListExport]`:

```csharp
[ListExport(false)]                                // not exportable
public ListResponse<MyRow> List(...)

[ListExport(Permission = "Northwind:Export", MaxRows = 5000)]
public ListResponse<OrderRow> List(...)
```

An action attribute takes precedence over an endpoint attribute. Its permission is required in addition to the global
permission. A zero `MaxRows` on the attribute uses the global setting.

The paging limits of the request handler, `DefaultPageSize` and `MaxPageSize` of `RequestHandlerSettings`, don't apply
to an export: `MaxRows` replaces them.

## Counts and Limits

With `format=info`, the List runs without its records, and the answer has the count and the limits:

```json
{ "TotalCount": 830, "MaxRows": 100000, "MaxListRows": 1000, "Formats": ["xlsx", "csv"] }
```

- `MaxRows` limits the files of the filter.
- `MaxListRows` is how many records a List call for all the records returns, by the paging limits of the request
  handler. It limits the exports that read the records with plain List calls, e.g. a PDF or a file the browser writes.

A server without the filter answers the same request as a plain List call, with `TotalCount` and no `Formats`.

The `Take` of a list response is the page size the handler used. So a caller that asked for all the records (a take of
zero) and gets a `Take` above zero with fewer records than `TotalCount` knows that a paging limit cut the list short.

## CSV Files

CSV files are UTF-8 with a byte order mark, so Excel reads the letters right. Values are written the same in any
culture: dates as `2026-12-11`, numbers as `1234.5`. Decimals have no trailing scale zeros.

Text that could run as a spreadsheet formula gets an apostrophe in front. This includes text starting with `=`, `+`,
`-`, `@`, a tab or a carriage return, even after leading whitespace. Titles are escaped too. Numeric values, including
negative numbers, are not escaped. Text inside a value that a spreadsheet could start a new cell with, e.g. after a semicolon or a line
break, is escaped in the same way, except for lists and phone numbers that start with `-` or `+`. Use `CsvExporter.EscapeFormula` if you
write CSV files yourself.

Register your own `ICsvExporter` to change the format, e.g. the separator.

## PDF Files

`PdfExportHelper.exportToPdf` writes a PDF in the browser from a List call. Pass `columns` to choose their order or
include hidden columns. Pass `request` to choose the records, e.g. selected rows. Without them, the helper uses the
visible columns and current request of the grid.

The helper resets paging to ask for all matching records. It refuses a partial result when the list reports that paging
limits cut it short. It shows load or write errors and returns `Promise<boolean>`: `true` when the PDF was written,
`false` when it was cancelled or failed.

Pass an `AbortSignal` as `signal` to stop an export, e.g. when the dialog that started it is closed:

```ts
const controller = new AbortController();
PdfExportHelper.exportToPdf({ grid, signal: controller.signal });
// later
controller.abort();
```

In a PDF file, a boolean that is true is written as `X`.
