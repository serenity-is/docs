# Filtering and Exporting Grades

## Quick Filtering + Excel/PDF Export

QuickFilter lets you narrow the grid down before exporting, and ColumnsPicker lets you choose which columns to include — so you can report on exactly the data you want. It's one of Serenity's handiest features for reporting.

<video alt="Quick filters and Excel/PDF export" controls preload="metadata" poster="img/08-filtering-and-exporting-grades-poster.png">
  <source src="img/08-filtering-and-exporting-grades.mp4" type="video/mp4" />
</video>

Add `[QuickFilter]` to the Grades columns you'll want to filter by:
```csharp
namespace CourseTutorial.CourseDB.Columns;

[ColumnsScript("CourseDB.Grades")]
[BasedOnRow(typeof(GradesRow), CheckNames = true)]
public class GradesColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? Id { get; set; }

    [QuickFilter]
    public string? FullName { get; set; }

    [QuickFilter]
    public string? CourseName { get; set; }

    [QuickFilter]
    public string? TermName { get; set; }

    public decimal? Midterm { get; set; }
    public decimal? Final { get; set; }
    public decimal? Average { get; set; }
}
```
![Quick filters in the Grades screen](./img/quick_filter.png)

Filtering and reporting are handled by the same grid infrastructure, so there's nothing extra to write.

## Add Excel and PDF Export Buttons

Exporting is just two toolbar buttons — Serenity's built-in helpers handle both formats, so there's almost no code.

First, make sure `GradesGrid` extends `EntityGrid<GradesRow>` (Sergen already generated this):
```typescript
import { EntityGrid } from '@serenity-is/corelib';
import { GradesColumns, GradesRow, GradesService } from '../../ServerTypes/CourseDB';
import { GradesDialog } from './GradesDialog';

export class GradesGrid extends EntityGrid<GradesRow> {
    static override [Symbol.typeInfo] = this.registerClass("CourseTutorial.CourseDB.GradesGrid");

    protected override getColumnsKey() { return GradesColumns.columnsKey; }
    protected override getDialogType() { return GradesDialog; }
    protected override getRowDefinition() { return GradesRow; }
    protected override getService() { return GradesService.baseUrl; }
}
```
### Override getButtons()

Add the export buttons in `getButtons()` (and add `import { ExcelExportHelper, PdfExportHelper } from "@serenity-is/extensions";` at the top of the file):
```typescript
protected override getButtons() {
    let buttons = super.getButtons();

    // Excel export button
    buttons.push(ExcelExportHelper.createToolButton({
        grid: this,
        service: GradesService.baseUrl + '/ListExcel',
        separator: true
    }));

    // PDF export button
    buttons.push(PdfExportHelper.createToolButton({
        grid: this
    }));

    return buttons;
}
```

### What each button does

- `ExcelExportHelper.createToolButton`: exports the grid to Excel. The `service` points at the backend endpoint, and `separator: true` adds a small gap before the button.
- `PdfExportHelper.createToolButton`: exports the grid to PDF on the frontend. Any filters or column selections you've applied show up in the PDF too.

### How the exports work

- **Excel** — the grid calls the generated `/ListExcel` endpoint. `GradesListHandler` reads the matching rows,
  `IExcelExporter` makes the file, and `ExcelContentResult.Create(...)` sends it to the browser.
- **PDF** — `PdfExportHelper` makes a List request and writes the file in the browser.

Both helpers use the grid's filters, sort order and visible columns. They request all matching rows, not just the
current page. If you configured server-side paging limits, the generated `ListExcel` endpoint can return a partial
file; the PDF helper refuses a result reported as partial.

For Excel and CSV exports with a row limit that refuses oversized files, see [Exporting Lists](../../grids/exporting.md).
The List export filter uses the List endpoint rather than the generated `ListExcel` endpoint.

### Why this is nice

- **Minimal code:** you only add the buttons — no custom backend or frontend to write.
- **Fully integrated:** exports automatically honor the grid's filters, sorting, and column selection.
- **Fast and reliable:** Serenity uses its built-in handler, exporter, and frontend helpers.
- **User-friendly:** users export the rows matching their filters.
- **Flexible columns:** with **ColumnsPicker**, users choose which columns to show, and the exports respect that choice.

![Columns picker in the grid](./img/default_columns_picker.png)

Excel and PDF buttons in the toolbar:

![Excel and PDF export buttons in the toolbar](./img/excel_pdf_screen.png)

Excel output example:

![Excel export output](./img/excel_screen.png)

PDF output example:

![PDF export output](./img/pdf_screen.png)

That's the whole export feature — users can export filtered, sorted data to Excel or PDF, pick their columns with ColumnsPicker, and generate reports without writing any extra logic.
