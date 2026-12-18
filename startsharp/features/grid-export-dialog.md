# Grid Export Dialog

The export dialog lets users export a grid as CSV, Excel or PDF. They choose:

- the rows: the selected ones, the ones the current filter matches, or all of them,
- the columns, in the order they want,
- the name of the file.

![The export dialog of the Orders grid, with the Excel format, the current filter and the columns of the grid](img/grid-export-dialog.png)

It is the `GridExportDialog` of Pro.Extensions. The Orders page of the Northwind sample in StartSharp uses it, see
`ProOrderGrid.tsx`.

## Adding the Button

`GridExportDialog.createToolButton` returns a toolbar button with the `export` action that opens the dialog:

```ts
import { GridExportDialog } from "@serenity-is/pro.extensions";

export class OrderGrid extends EntityGrid<OrderRow> {

    protected override getButtons() {
        const buttons = super.getButtons();
        buttons.push(GridExportDialog.createToolButton({ grid: this }));
        return buttons;
    }
}
```

The Orders sample replaces the Excel and PDF buttons of the base grid with it. With the page header placement of
StartSharp, add `"export"` to `pageInitDefaults.pageHeaderActions` in `pageheader-init.ts` to show it in the header,
next to the add button.

You can also open it from code with `GridExportDialog.open({ grid: this })`.

## How the Files Are Written

- **Excel and CSV of a grid with a list service** come from the server, through the List call of the grid and the
  `ListExportFilter`, see [Exporting Lists](../../grids/exporting.md). The file has the same records as the grid,
  read with its filters and permissions.
- **Your own endpoints** can write them instead, with the `services` option. They get the list request, with the
  chosen columns in `ExportColumns`.
- **A grid without a list service**, e.g. one of local data, gets its CSV and Excel files written in the browser.
  The Excel file is a real `.xlsx` workbook, with the types of the values, a bold header row that stays in view, and
  filters.
- **When the server has no export filter**, or doesn't know the columns key of the grid, the browser writes them too,
  from a List call.
- **PDF** is written in the browser with `PdfExportHelper`, from a List call.

For the server export, the dialog offers only the columns of the columns type. A column that the grid adds in its own
code is greyed out there, and can be exported as CSV or Excel written in the browser.

## Rows

- **Selected rows** are the checked rows of the grid. They are read again from the server by their ids.
- **Current filter** is the rows that the filters, the quick filters and the search of the grid match, in its sort
  order.
- **All rows** leave out those filters.

A grid that always has a fixed filter, e.g. the orders of one customer, gives an `allRows` function that keeps it:

```ts
GridExportDialog.createToolButton({
    grid: this,
    allRows: request => {
        const customerID = request.EqualityFilter?.CustomerID;
        delete request.Criteria;
        delete request.ContainsText;
        request.EqualityFilter = { CustomerID: customerID };
        return request;
    }
});
```

Use it also to clear a filter that a quick filter writes to a property of the request, e.g. `ProductID`. The selected
rows are read with the same request, plus their ids. `allRows: false` hides the choice.

## Counts and Limits

When the dialog opens, it asks the server how many rows each choice has and what the limit of the export is. It shows
the limit, e.g. "Up to 100,000 rows can be exported". When the chosen rows are more than that, it says so and doesn't
export, so the user never gets a file that is cut short. The limit is `MaxRows` of the export options for the files of
the server. For PDF and the files written from a List call, it is the paging limit of the request handler.

It also shows the error of the server, e.g. when the user may not export the list.

## Options

| Option | Description |
| --- | --- |
| `grid` | The grid to export. |
| `formats` | The formats to offer, CSV, Excel and PDF by default. PDF needs a list service. |
| `defaultFormat` | The format chosen when the dialog opens, unless the user chose another one before. Excel by default. |
| `columnsKey` | The columns key for the server export, the one of the grid by default. `null` writes the files in the browser. |
| `services` | Your own endpoints for `csv` and `xlsx`, e.g. `{ xlsx: "Northwind/Order/ListExcel" }`. |
| `title` | The title for the dialog, the file and the sheet, instead of the title of the grid. |
| `loadInfo` | Gets the number of the rows and the limit, instead of the request of the dialog, for a list service with a limit of its own. |
| `partial` | Exports the first rows when there are more than the limit, and says so in the dialog and the file name. Such an export is refused by default. Only for files written in the browser. |
| `info` | Labels and values for a second sheet of an Excel file written in the browser, e.g. the filters. `infoSheetName` is its name. |
| `allRows` | `false` to hide "All rows", or a function that returns the request of all the rows. |
| `selectedKeys` | Returns the ids of the selected rows, the checked rows of the grid by default. |
| `fileName` | The name of the file, the title of the grid and the date by default. |
| `exportValue` | The value of a column in a file the browser writes, e.g. for a column that shows several fields. |
| `pdfOptions` | Options of the PDF, see `PdfExportHelper`. |
| `storageKey` | The key the last format and header choice are kept under, the columns key by default. `null` doesn't keep them. |

`GridExportDialog.defaults` has the defaults of all dialogs. Change them in a script that runs at the start of the
app, e.g. to choose CSV first:

```ts
GridExportDialog.defaults.defaultFormat = "csv";
```
