# Reporting

Serenity has a server-side reporting system for generating HTML, PDF, Excel, and CSV output from your data. A report is a plain class that implements `IReport`; the framework provides a registry, factory, renderer, and HTML-to-PDF converters to turn it into a downloadable file.

## Defining a Report

A report is any class implementing [`IReport`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReport.md), which has a single `GetData()` method. Mark it with [`[Report]`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportAttribute.md) so the registry discovers it, and optionally `[CategoryName]`, `[DisplayText]`, and `[RequiredPermission]`:

```cs
[Report, RequiredPermission(PermissionKeys.General)]
[CategoryName("Northwind/Orders"), DisplayText("Customer Gross Sales")]
public class CustomerGrossSalesReport(ISqlConnections sqlConnections, ITextLocalizer localizer, IServiceProvider serviceProvider) : IReport, IDataOnlyReport
{
    [DisplayText("Start Date")]
    public DateTime? StartDate { get; set; }

    [DisplayText("End Date")]
    public DateTime? EndDate { get; set; }

    public object GetData()
    {
        using var connection = SqlConnections.NewFor<SalesByCategoryRow>();
        return connection.Query<Item>("CustomerGrossSales",
            param: new { startDate = StartDate, endDate = EndDate },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public List<ReportColumn> GetColumnList()
    {
        return ReportColumnConverter.ObjectTypeToList(typeof(Item), ServiceProvider, Localizer);
    }

    [BasedOnRow(typeof(CustomerGrossSalesRow), CheckNames = true)]
    public class Item
    {
        public string? CustomerId { get; set; }
        public string? ContactName { get; set; }
        public int? ProductId { get; set; }
        public string? ProductName { get; set; }
        [CellDecorator(typeof(AmountDecorator))]
        public decimal GrossAmount { get; set; }
    }

    public class AmountDecorator : BaseCellDecorator
    {
        public override void Decorate()
        {
            var item = Item as Item;
            if (item.GrossAmount > 1000)
                Foreground = "#ff0000";
            else if (item.GrossAmount > 500)
                Foreground = "#ffa500";
        }
    }
}
```

This is the Northwind `CustomerGrossSalesReport` — a data-only report (Excel/CSV). Public properties like `StartDate`/`EndDate` are the report parameters, shown in the report dialog and populated by the factory. A property without a public setter or with
`[JsonIgnore]` isn't populated, unless it has `[JsonInclude]`, so use one of them for what the user shouldn't set.

A report without a `[RequiredPermission]`, on its class or a base class, is for all signed-in users. Use
`[RequiredPermission("*")]` if it is for everybody.

[`BaseReport`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/BaseReport.md) is a convenient base class that also implements [`IReportWithAdditionalData`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportWithAdditionalData.md) (for reports that return extra datasets).

## Report Factory

[`IReportFactory`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportFactory.md) creates a report instance by its key and populates it from JSON parameters. [`ReportFactoryExtensions.Create<TReport>()`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportFactoryExtensions.md) is the typed helper:

```cs
var report = reportFactory.Create<CustomerGrossSalesReport>(r => {
    r.StartDate = new DateTime(2024, 1, 1);
    r.EndDate = new DateTime(2024, 12, 31);
});
```

### DefaultReportFactory

[`DefaultReportFactory`](../api/dotnet/Serenity.Net.Web/Serenity.Reporting/DefaultReportFactory.md) is the default `IReportFactory`. Its `Create(reportKey, reportOptions, validatePermission)` looks up the report type in the `IReportRegistry` (optionally validating the report's permission), creates an instance through DI (`ActivatorUtilities.CreateInstance`, so the report's constructor dependencies are resolved from the request services), and populates its properties from the `reportOptions` JSON string via `SetParams` (`JSON.PopulateObject`).

## Report Registry

[`IReportRegistry`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportRegistry.md) (implemented by [`ReportRegistry`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportRegistry.md)) discovers all `[Report]`-marked types from the type source and groups them by `[Category]`. It also enforces the report's `[RequiredPermission]` — `GetAvailableReportsInCategory` only returns reports the current user can access.

A report can have its own permission for scheduling, besides the permission to run it and the general permission to
schedule reports. Set it with `SchedulePermission` of `[Report]`:

```cs
[Report("Northwind.SalesByCategory", SchedulePermission = "Northwind:ScheduleSales")]
```

It is `null` by default, so existing reports need no change, and `SpecialPermissionKeys.Deny` lets nobody schedule the
report. The registry has it as the `SchedulePermission` of the report, and the
[scheduling of StartSharp](../startsharp/features/background-pdf-reports.md#choosing-the-reports-that-can-be-scheduled)
checks it on the server. In StartSharp you can also decide in code with an `IReportSchedulePolicy`.

## Data-Only Reports (Excel / CSV)

[`IDataOnlyReport`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IDataOnlyReport.md) marks a report that has no design — just data and columns, used for Excel/CSV export. [`TabularDataReport`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/TabularDataReport.md) is a ready-made implementation that takes an `IEnumerable` of data plus either a list of [`ReportColumn`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportColumn.md)s or a columns type.

[`IExcelExporter`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IExcelExporter.md) exports data to an Excel file, deriving columns from a columns type via [`ReportColumnConverter`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportColumnConverter.md). The [`GenerateCsvRequest`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/GenerateCsvRequest.md) and [`GenerateExcelFileRequest`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/GenerateExcelFileRequest.md) models are the request shapes for the CSV/Excel export endpoints.

Date columns use the date format of the current language, and show the time unless the field is `DateOnly`. Add
`[DisplayFormat]` to a column to choose another format. Standard .NET formats like `n2`, `p0` or `D` also work in Excel files.

UTC dates, e.g. of a field with `[DateTimeKind(DateTimeKind.Utc)]`, are written to Excel files in local time. The List export
filter uses the time zone of the user's browser, other exports the one in the settings, or else of the server. Excel has no dates
before 1900, so these are written as text. You can change the defaults in `appsettings.json`:

```json
"ExcelExport": {
    "ConvertUtcDates": true,
    "TimeZone": "Europe/Istanbul",
    "MaxParallelLargeExports": 4,
    "LargeExportCells": 200000,
    "LargeExportWaitSeconds": 60
}
```

- `ConvertUtcDates`: set it to `false` to keep the dates in UTC.
- `TimeZone`: the time zone to use when the one of the user is not known.
- `MaxParallelLargeExports`: large files need much memory, so only this many are prepared at once. Others wait up to
  `LargeExportWaitSeconds`. A file is large if its rows multiplied by its columns reach `LargeExportCells`. `0` is no limit.

To export a List service without defining a report, use the List export filter. It supports Excel and CSV, applies the
List's filters and permissions, and has its own row limit. See [Exporting Lists](../grids/exporting.md).

The report toolbar has a CSV export button next to Excel, and structured reports (see below) can be exported to CSV with
their main table.

## Structured Reports

A structured report gives its result once, as data, and the same result is used for everything: it is shown on a page (KPIs,
a chart, one or more tables), exported to Excel with a sheet per table, exported to CSV with its main table, and rendered to
PDF, without a separate design for each.

```cs
[Report("Northwind.SalesByCategory"), CategoryName("Northwind/Sales"), DisplayText("Sales by category")]
[RequiredPermission(PermissionKeys.General)]
public class SalesByCategoryReport(IServiceProvider serviceProvider, ITextLocalizer localizer) : IStructuredReport
{
    [DisplayText("Start Date")]
    public DateTime? StartDate { get; set; }

    public object? GetData() => null;

    public async Task<StructuredReportResult> GetResultAsync(CancellationToken cancellationToken = default)
    {
        var items = await GetItemsAsync(cancellationToken); // load the rows of the report
        return new StructuredReportResult
        {
            Kpis = [new StructuredKpi { Label = "Revenue", Value = items.Sum(x => x.Total),
                Kind = ReportValueKind.Money }],
            Chart = new StructuredChart
            {
                Type = StructuredChartType.Bars,
                Labels = [.. items.Select(x => x.CategoryName)],
                Series = [new StructuredChartSeries { Name = "Sales",
                    Values = [.. items.Select(x => (double?)x.Total)] }],
                Kind = ReportValueKind.Money
            },
            Tables = [new StructuredTable
            {
                Key = "categories",
                Title = "Categories",
                Columns = ReportColumnConverter.ObjectTypeToList(typeof(Item), serviceProvider, localizer),
                Rows = items
            }]
        };
    }

    public class Item
    {
        public string? CategoryName { get; set; }

        [ReportColumnOptions(ReportValueKind.Money, Total = ReportTotalKind.Sum)]
        public decimal Total { get; set; }
    }
}
```

- [IStructuredReport](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IStructuredReport.md) extends `IReport`: its
  `GetResultAsync` returns a [StructuredReportResult](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/StructuredReportResult.md),
  and its inherited `GetData`/`GetDataAsync` return that result too, so the rest of the report pipeline needs no special case.
- A result has `Tables` (the first one is the main table, the others are details on their own Excel sheets), `Kpis`, an
  optional `Chart` ([StructuredChart](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/StructuredChart.md) of type
  `Columns`, `Bars`, `Line`, `Donut`, `Map` or `Segments`), and an `EmptyText` for a table without rows.
- [StructuredTable](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/StructuredTable.md) has `Key`, `Title`,
  `Columns` (a `ReportColumn` list, which `ReportColumnConverter.ObjectTypeToList` can build from a type), `Rows` and an
  optional `Totals` dictionary for columns whose total is computed by the report, e.g. a ratio.
- [StructuredKpi](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/StructuredKpi.md) has a `Label`, a `Value`, its
  `Kind` (see `ReportValueKind`), a `Note` and a `Tone` (`ok`, `warn`, `danger`, `info`, `muted`).

[`IStructuredReportRenderer`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IStructuredReportRenderer.md) renders a
structured report to the format of the options (`xlsx`, `csv`, `pdf`, ...). `DefaultReportRenderer` routes a structured
report to it, and the report metadata tells the client `IsStructuredReport`, so the print/PDF buttons stay with the reports
that have a design while the structured ones get Excel and CSV. The open-source framework only defines the abstractions: in
StartSharp, `services.AddStructuredReports()` registers the renderers and the `ReportsPage` of `Serenity.Pro.Extensions`
lists and runs them.

### Date Ranges

A `DateRangeEditor` parameter keeps the name of a range like *This Month*, not its days, so a scheduled report is for the current month
at every run. In StartSharp, implement `IReportDateRanges` to show the days beside the name, e.g.
"Period: This Month (12/1/2026 - 12/31/2026)", on the page, in the PDF and in the email of a schedule. The report tells them itself, as
only it knows the current day it used, e.g. in the time zone of the business. The Excel, CSV and PDF buttons of the page then send the
days of the result on the screen, so a file downloaded after the month changes is still for the same month. A run
that is opened from the *Recently run* list is for the days it had too, while a schedule and a saved view follow the current date:

```cs
public class SalesReport : IStructuredReport, IReportDateRanges
{
    private readonly Dictionary<string, DateRangeValue> dateRanges = [];

    [DisplayText("Period"), DateRangeEditor, Required]
    public string? Period { get; set; } = "This Month";

    // by the names of the parameters
    public IReadOnlyDictionary<string, DateRangeValue> GetDateRanges() => dateRanges;

    public async Task<StructuredReportResult> GetResultAsync(CancellationToken cancellationToken = default)
    {
        var range = DateRangeValue.Parse(Period) ?? DateRangeValue.Parse("This Month")!;
        dateRanges[nameof(Period)] = range;
        // load the rows from range.Start until range.EndExclusive
    }
}
```

### Saved Views

The reports page of StartSharp has a **Views** button for each structured report that has parameters. Users save the parameters in the
form with a name, e.g. *Beverages this month*, and pick it later to run the report with them again. They can rename, replace and delete
their views, which are kept in their user preferences, so the views of a user are not shown to the others. A view keeps the name of a
range like *This Month*, so it follows the current date.

![The saved views of a report](img/report-saved-views.webp)

### Extending the Reports Page

`ReportsPage` runs a structured report with a `ReportRunner`. To open a report with parameters, e.g. from a link of another page, call
`open` with its key. It can be called as soon as the page is created, and the report is run once, when the list is loaded:

```ts
export default () => {
    const page = panelPageInit(ReportsPage, { category: "Northwind" });
    const period = new URLSearchParams(location.search).get("period");
    if (period)
        page.open("Northwind.SalesByPeriod", { Period: period });
    return page;
};
```

A report that is not a structured one opens in its dialog with the parameters. Open the dialog yourself with
`new ReportDialog({ reportKey, params })`.

You can translate the buttons of the report dialog, the default title of report buttons and the title of the reports page
with the `Controls.ReportDialog.*` text keys.

Override `createRunner` to use a class of your own, or to set the options of the runner. Keep the ones the page gives, as they have its
callbacks. `onReady` is called when the form is loaded, before the first run, also if a required parameter has no value yet:

```ts
export class MyReportsPage extends ReportsPage {
    protected override createRunner(options: WidgetProps<ReportRunnerOptions>) {
        return new ReportRunner({
            ...options,
            // fill in the form; the first run uses it
            onReady: runner => void runner.setParams({ ...runner.getParams(), GroupBy: "Week" }, false)
        });
    }
}
```

- `runner.getParams()` returns the parameters in the form, also the ones that are changed after the last run.
- `runner.setParams(params)` fills in the form, and runs the report. The parameters that are not given get their initial values. Pass
  `false` as the second argument to leave the result as it is.
- A derived page finds the runner of the report that is shown in `this.runner`.

If you create a `ReportRunner` yourself, set its `views` option to a `new ReportSavedViews(reportKey)` to add the **Views** button.

### Report Column Options

The [ReportColumnOptionsAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportColumnOptionsAttribute.md) on a
property of the row type tells how its column is shown, exported and totalled, and `ReportColumnConverter` copies the options
to the `ReportColumn`:

```cs
public class Item
{
    [ReportColumnOptions(ReportValueKind.Money, Total = ReportTotalKind.Sum)]
    public decimal Total { get; set; }

    [ReportColumnOptions(Link = "~/Northwind/Customer#view/{CustomerID}")]
    public string? CustomerName { get; set; }

    [ReportColumnOptions(Tone = "StateTone")]
    public string? State { get; set; }
}
```

- `Kind` (`ReportValueKind`: `Text`, `Integer`, `Number`, `Money`, `Percent`, `Date`, `DateTime`) decides the formatting.
- `Total` (`ReportTotalKind.Sum` or `Average`) computes the totals row.
- `Link` makes the value a link, with the names of the row properties in braces.
- `Tone` names the row property that holds the tone of the value (e.g. `ok`, `danger`), which shows it as a badge.

### Report Categories

[ReportCategoryAttribute](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportCategoryAttribute.md) is an assembly
level attribute that describes a category of reports, for a page that lists them in groups:

```cs
[assembly: ReportCategory("Northwind/Sales", Description = "Revenue over time",
    IconClass = "fa fa-chart-bar", Order = 1)]
```

Its `Title` defaults to the last segment of the key, its `Description` and `IconClass` are also the defaults of its reports
that have none, and `Order` places it among its siblings. `Report.Category.{Key}` texts (with dots in place of the slashes)
override the title and description.

### Unlisted Reports

A report that needs a record to run, e.g. the details of an order or the minutes of a meeting, is opened from the page of that
record, not from a list of reports. `Unlisted` of `[Report]` leaves it out of every list, including a page that lists all
reports, while it still runs by its key:

```cs
[Report("Northwind.OrderDetail", Unlisted = true)]
```

`IReportRegistry.GetAvailableReportsInCategory` and `HasAvailableReportsInCategory` skip it, and `GetReport` finds it.

## Cell Decorators

[`ICellDecorator`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ICellDecorator.md) lets you style individual cells during Excel export (background, foreground, format). Derive from [`BaseCellDecorator`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/BaseCellDecorator.md) and attach it to a column with [`[CellDecorator]`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/CellDecoratorAttribute.md) — see the `AmountDecorator` example above. [`EnumDecorator`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/EnumDecorator.md) is a built-in decorator that displays enum values by their description.

## Report Rendering

[`IReportRenderer`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportRenderer.md) renders a report to a file. It takes the report and [`ReportRenderOptions`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportRenderOptions.md) (preview mode, report key/params, export format) and returns a [`ReportRenderResult`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportRenderResult.md) with the content bytes, file name, extension, and MIME type.

- [`[ReportDesign]`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ReportDesignAttribute.md) — points an HTML report at its CSHTML design file.
- [`ICustomFileName`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ICustomFileName.md) / [`ICustomTitle`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ICustomTitle.md) — customize the output file name / report title.
- [`IReportCallbackInterceptor`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportCallbackInterceptor.md) — intercepts render callbacks (used for impersonation during report rendering).

### DefaultReportRenderer

[`DefaultReportRenderer`](../api/dotnet/Serenity.Net.Web/Serenity.Reporting/DefaultReportRenderer.md) is the default `IReportRenderer`. Its `Render(report, options)` dispatches based on the report type:

| Report type | Rendered as |
| --- | --- |
| `IDataOnlyReport` | Excel (`.xlsx`) via `IDataReportExcelRenderer` |
| `IStructuredReport` | The format of the options (`xlsx`, `csv`, `pdf`, ...) via `IStructuredReportRenderer` |
| `IExternalReport` | A redirect URI returned by the report's `GetData()` |
| HTML report (`IReport`) | HTML or PDF depending on `options.ExportFormat` |

For HTML reports, **preview mode** returns the view name and model so the page can render the report in the browser; **HTML export** renders the report's Razor view to a string via `TemplateHelper.RenderViewToString`; and **PDF export** delegates to `IHtmlReportPdfRenderer`. The view name comes from the report's `[ReportDesign]` attribute, and the renderer sets `Printing` and `AdditionalData` view data (from `IReportWithAdditionalData`) so the view can adapt.

The generated file names include the minutes and the seconds (`yyyyMMdd_HHmmss`), so two reports rendered in the same hour do
not collide.

### Asynchronous Rendering

Rendering a PDF, especially with a headless browser, takes long enough to block a request thread, and should stop when the
user leaves the page. Every step has an asynchronous counterpart, whose default implementation calls the synchronous method,
so existing implementations keep working:

| Synchronous | Asynchronous |
| --- | --- |
| `IReport.GetData()` | `IReport.GetDataAsync(cancellationToken)` |
| `IReportRenderer.Render(report, options)` | `IReportRenderer.RenderAsync(report, options, cancellationToken)` |
| `IHtmlToPdfConverter.Convert(options)` | `IHtmlToPdfConverter.ConvertAsync(options, cancellationToken)` |
| `IReportCallbackInterceptor.InterceptCallback(...)` | `IReportCallbackInterceptor.InterceptCallbackAsync(...)` |

A report that gets its data asynchronously (e.g. from a database or a service) overrides `GetDataAsync` instead of
`GetData`, and the renderer awaits it. `DefaultReportRenderer` and `HtmlReportPdfRenderer` render asynchronously, and so does the
Puppeteer converter of StartSharp.

> **Breaking change:** the `Render` and `Download` actions of `ReportController` (Serenity.Extensions) return
> `Task<ActionResult>` and pass `RequestAborted` to the renderer, so a slow PDF is cancelled with its request. Code that calls
> them directly, and tests that asserted on their result, have to await them.

The callback ticket (impersonation and transient grants) is applied with `ApplyTicket` and reverted with `UndoTicket` around
asynchronous callbacks too, so a report that renders in the background keeps the permissions of the user it belongs to.

## HTML → PDF

[`IHtmlToPdfConverter`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IHtmlToPdfConverter.md) converts HTML to PDF using an [`IHtmlToPdfOptions`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IHtmlToPdfOptions.md) (URL, cookies, page size, margins, etc.). An HTML report implements [`ICustomizeHtmlToPdf`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/ICustomizeHtmlToPdf.md) to tweak those options:

```cs
[Report("Northwind.OrderDetail", Unlisted = true)]
[ReportDesign(MVC.Views.Order.OrderDetailReport)]
[RequiredPermission(PermissionKeys.General)]
public class OrderDetailReport(ISqlConnections sqlConnections) : IReport, ICustomizeHtmlToPdf
{
    public int OrderID { get; set; }

    public object GetData() { /* ... */ }

    public void Customize(IHtmlToPdfOptions options)
    {
        options.MarginsAll = "2cm";
    }
}
```

The open-source framework ships a WKHTML-to-PDF converter (`WKHtmlToPdfConverter`), registered by `AddHtmlToPdf()` (part of `AddReporting()`). The [`[UseWKHtmlToPdf]`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/UseWKHtmlToPdfAttribute.md) attribute (and the obsolete `[UseChromeHtmlToPdf]`) lets a report opt into a specific converter.

### PDF Document Title

For Puppeteer, an HTML report's `<title>` takes precedence. If the page has no title, `HtmlReportPdfRenderer`
sets `IHtmlToPdfOptions.DefaultTitle` from the report registry title (for example its `[DisplayName]`) before calling
`ICustomizeHtmlToPdf.Customize`, so a report can change the fallback there:

```cs
public void Customize(IHtmlToPdfOptions options)
{
    options.DefaultTitle = "Invoice " + OrderID;
}
```

A derived `HtmlReportPdfRenderer` can override `GetDefaultTitle`; pass its optional `IReportRegistry` constructor
argument to use the registry fallback. Without a title or fallback, the page URL is used. WKHtmlToPdf does not use
`DefaultTitle`. Puppeteer's in-process origin is `https://report.internal`; requests to it run in memory, not over
the network.

### WKHtmlToPdf

[`WKHtmlToPdf`](../api/dotnet/Serenity.Net.Web/Serenity.Reporting/WKHtmlToPdf.md) is the converter class. It implements `IHtmlToPdfOptions` and its `Execute()` method resolves the `ExecutablePath`, builds the wkhtmltopdf command-line arguments from the options (page size/width/height, margins, orientation, DPI, zoom, print media type, background, header/footer HTML, cookies, footer/header replacements, local file access, custom args), runs the process (up to `TimeoutSeconds`, default 300, then it is stopped), and reads the generated PDF from a temporary file.

The `Cookies` of the options are sent only to the host of `Url`. If a header, footer or additional page on another host needs a cookie, pass it yourself. wkhtmltopdf sends such a cookie to all hosts that the pages load files from, so don't do it with the ones of your users:

```cs
options.CustomArgs.AddRange(["--cookie", "theme", "dark"]);
```

### WKHtmlToPdfConverter

[`WKHtmlToPdfConverter`](../api/dotnet/Serenity.Net.Web/Serenity.Reporting/WKHtmlToPdfConverter.md) is the [`IWKHtmlToPdfConverter`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IWKHtmlToPdfConverter.md) implementation registered by `AddHtmlToPdf()`. Its `Convert(options)` method creates a `WKHtmlToPdf` with the resolved executable path and executes it. `GetExecutablePath()` locates the `wkhtmltopdf` executable by checking, in order: the `WKHtmlToPdf:ExecutablePath` setting, the Serenity assembly directory, the web content root / `App_Data/Reporting` / `bin` folders, and the system `PATH`.

### WKHtmlToPdfSettings

[`WKHtmlToPdfSettings`](../api/dotnet/Serenity.Net.Web/Serenity.Reporting/WKHtmlToPdfSettings.md) holds the configuration, bound from the `WKHtmlToPdf` section:

```json
{
  "WKHtmlToPdf": {
    "ExecutablePath": "C:\\Tools\\wkhtmltopdf.exe"
  }
}
```

### Address of the Site

The converters open the report page of your site on the server, with the session of the user. Set the address that the server
should use for this:

```json
{
  "EnvironmentSettings": {
    "SiteInternalUrl": "http://localhost:5000"
  }
}
```

`SiteExternalUrl` is used if you don't set it. If you set neither, the address of the current request is used only when it is one
of the server itself, or when `AllowedHosts` limits the hosts of your site. Otherwise the server opens the address that it
listens on.

### Setting Up wkhtmltopdf

To use WKHTML-to-PDF you need the `wkhtmltopdf` executable on the server:

1. Download a stable build for your platform from [wkhtmltopdf.org](https://wkhtmltopdf.org/downloads.html).
2. Place it somewhere the converter can find it — e.g. `App_Data/Reporting/`, the `bin` folder, or on the system `PATH` — or set `WKHtmlToPdf:ExecutablePath` explicitly.

> **Note:** StartSharp ships with the **Puppeteer** HTML-to-PDF converter instead, which uses a headless browser and is registered before `AddReporting()` so it wins over the WKHTML converter (see the Puppeteer section below).

## The Report Callback Mechanism

HTML reports are rendered to PDF by a headless browser on the server. With WKHTML, the converter **calls back into
the web site** to fetch the report's HTML, then prints that page to PDF. The callback URL points at the report render
action (`Serenity.Extensions/Report/Render`) with the report key and parameters. StartSharp's Puppeteer converter
normally uses in-process requests instead, as described below; it falls back to callbacks when the pipeline is unavailable.

The callback URL is built by [HtmlReportCallbackUrlBuilder](../api/dotnet/Serenity.Extensions/Serenity.Reporting/HtmlReportCallbackUrlBuilder.md) (the default [IHtmlReportRenderUrlBuilder](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IHtmlReportRenderUrlBuilder.md)), which resolves the site's **internal** URL through `ISiteAbsoluteUrl.GetInternalUrl()`. It also forwards the current user's authentication and language cookies (plus a short-lived report auth cookie) so the callback renders the report with the same permissions.

It also sends the cultures of the current request or job in a `ReportCultures` cookie. An application with the site
languages of StartSharp renders the report with these, so the PDF has the same language and formats as the page.

### `ISiteAbsoluteUrl` and `SiteAbsoluteUrl`

[`ISiteAbsoluteUrl`](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/ISiteAbsoluteUrl.md) provides the absolute base URL of the site (including the path base). It has two methods:

- `GetInternalUrl()` — the internal/local URL used for report callbacks (and similar server-to-self requests).
- `GetExternalUrl()` — the external/public URL used for links in emails etc.

The default implementation, [`SiteAbsoluteUrl`](../api/dotnet/Serenity.Extensions/Serenity.Extensions/SiteAbsoluteUrl.md), resolves them as follows:

| Method | Resolution order |
| --- | --- |
| `GetInternalUrl()` | 1. `EnvironmentSettings:SiteInternalUrl` → 2. `EnvironmentSettings:SiteExternalUrl` → 3. current HTTP request base URL |
| `GetExternalUrl()` | 1. `EnvironmentSettings:SiteExternalUrl` → 2. current HTTP request base URL |

If neither setting is available and there's no HTTP request, both methods throw with a message telling you to configure `EnvironmentSettings`.

### `EnvironmentSettings`

[`EnvironmentSettings`](../api/dotnet/Serenity.Extensions/Serenity.Extensions/EnvironmentSettings.md) is read from the `EnvironmentSettings` section of `appsettings.json`:

```json
{
  "EnvironmentSettings": {
    "SiteExternalUrl": "https://myapp.example.com/",
    "SiteInternalUrl": "http://localhost:5050/",
    "RequireSiteUrl": true
  }
}
```

- `SiteExternalUrl` — the publicly accessible URL, used for link generation in emails etc. Set it in production: without it, `GetExternalUrl()` uses the host of the current request, which its sender can choose unless `AllowedHosts` lists the hosts of your site. When links fall back to a request host that is not loopback while `AllowedHosts` allows any host, a warning is logged once. A production site also logs a warning when it starts with neither of these settings.
- `RequireSiteUrl` — makes this warning an error (default `false`), so your site doesn't start in production until you set `SiteExternalUrl` or `AllowedHosts`. It is `true` in the `appsettings.json` of new projects.
- `SiteInternalUrl` — the internally accessible, local-network URL, used for report tools to call back into the site. `GetInternalUrl()` prefers it over the current request's base URI and the external URL.

> **Why `SiteInternalUrl` matters:** when the site is behind a reverse proxy or load balancer, the public URL may not be reachable from the server itself. The headless browser used for PDF rendering runs on the server, so it must call back through a URL the server can reach — that's what `SiteInternalUrl` provides. If it's not set, the callback falls back to the current request's base URL (which is usually fine in development).

`ISiteAbsoluteUrl` is registered by `AddHtmlToPdf()` (part of `AddReporting()`):

```cs
services.TryAddSingleton<ISiteAbsoluteUrl, SiteAbsoluteUrl>();
```

## PuppeteerHtmlToPdf (StartSharp)

StartSharp replaces the WKHTML converter with **PuppeteerHtmlToPdf**, which renders PDFs with a headless Chrome (or Firefox) browser via PuppeteerSharp. It's part of **Serenity.Pro.Extensions** (premium, StartSharp only).

`PuppeteerHtmlToPdfConverter` implements `IHtmlToPdfConverter`. It launches a headless browser, navigates to the report
URL, and prints it to PDF. By default `AddPuppeteerHtmlToPdf()` registers in-process requests: HTML report requests to
`https://report.internal` run through the application pipeline in memory as the current user, without a site URL or
cookies. WKHTML and an unavailable in-process pipeline use the [callback mechanism](#the-report-callback-mechanism)
instead. Pass `inProcessRequests: false` to `AddPuppeteerHtmlToPdf` to use callbacks. On first use it downloads the
browser (Chrome by default) into `App_Data/chrome` (or `App_Data/firefox`) unless an executable path is configured.

### Initialization in Startup.cs

In StartSharp's `Startup.cs`, `AddPuppeteerHtmlToPdf()` is called right before `AddReporting()`:

```cs
services.AddPuppeteerHtmlToPdf()
    .AddReporting();
```

`AddPuppeteerHtmlToPdf()` registers `PuppeteerHtmlToPdfConverter` as the `IHtmlToPdfConverter` implementation:

```cs
public static IServiceCollection AddPuppeteerHtmlToPdf(this IServiceCollection collection)
{
    collection.TryAddSingleton<IHtmlToPdfConverter, PuppeteerHtmlToPdfConverter>();
    return collection;
}
```

Because it's registered before `AddReporting()` (which would otherwise register the WKHTML converter), the Puppeteer converter is the active `IHtmlToPdfConverter` in StartSharp.

### Configuration

`PuppeteerHtmlToPdfSettings` is read from the `PuppeteerHtmlToPdf` section of `appsettings.json`:

```json
{
  "PuppeteerHtmlToPdf": {
    "Product": "Chrome",
    "DownloadPath": "App_Data/chrome",
    "ExecutablePath": "",
    "CustomArgs": ["--no-sandbox"]
  }
}
```

- `Product` — `Chrome` (default) or `Firefox`.
- `DownloadPath` — where the browser is downloaded via PuppeteerSharp's `BrowserFetcher` (defaults to `App_Data/chrome` or `App_Data/firefox` under the content root).
- `ExecutablePath` — use an already-installed browser executable instead of downloading one.
- `CustomArgs` — extra command-line arguments passed to the browser.
- `KeepBrowserOpen` — keeps the browser open for the next PDF (default `true`), until nobody needs it for `BrowserIdleTimeout` seconds (default 300).
- `MaxConcurrentPages` — how many PDFs are made at the same time (default 4), also when the browser isn't kept open. Others wait.

`HeaderHtmlUrl` and `FooterHtmlUrl` can't be the address of a page here, as they can with wkhtmltopdf. Set them to the HTML of the
template, or a data URI that has it. An element with the class `pageNumber` or `totalPages` gets the number.

### Chrome Does Not Start on Ubuntu 23.10 or Later

On Ubuntu 23.10 and later, AppArmor does not let a program use unprivileged user namespaces unless it has a profile
that allows it, and the sandbox of Chrome needs them. The Chrome that is downloaded has no such profile, so the first
PDF fails with an error like this:

```text
PuppeteerSharp.ProcessException: Failed to launch browser! The browser process exited with code 134.
FATAL:content/browser/zygote_host/zygote_host_impl_linux.cc ... No usable sandbox! If you are running on Ubuntu 23.10+
or another Linux distro that has disabled unprivileged user namespaces with AppArmor, see ...
```

It can also start after an update of the packages, as a new version of PuppeteerSharp downloads a new version of
Chrome into another folder.

Add a profile for the downloaded Chrome, e.g. `/etc/apparmor.d/myapp-chrome`, with the folder of your application.
The `*` is for the version, so that the next download is covered too:

```text
abi <abi/4.0>,
include <tunables/global>

profile myapp-chrome /var/www/myapp/App_Data/chrome/Chrome/*/chrome-linux64/chrome flags=(unconfined) {
  userns,
  include if exists <local/myapp-chrome>
}
```

Then load it, and restart the application:

```bash
sudo apparmor_parser -r /etc/apparmor.d/myapp-chrome
```

The path is the one in the error, under `DownloadPath` if you set it. A browser that is installed with the packages of
the system, and set as `ExecutablePath`, has a profile of its own and does not need this.

`"CustomArgs": ["--no-sandbox"]` also makes Chrome start, but it then runs without its sandbox, so prefer the profile
on a server. In a container, where user namespaces are often not available at all, `--no-sandbox` is the usual choice.

## See Also

- [Service Endpoints](service_endpoints.md)
- [Service Models](service-models.md)
- [Uploads](upload.md)
- API reference: [`IReport`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReport.md),
  [`IReportFactory`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportFactory.md),
  [`IReportRegistry`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportRegistry.md),
  [`IDataOnlyReport`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IDataOnlyReport.md),
  [`IReportRenderer`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IReportRenderer.md),
  [`IHtmlToPdfConverter`](../api/dotnet/Serenity.Net.Services/Serenity.Reporting/IHtmlToPdfConverter.md)