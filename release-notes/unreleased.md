# Unreleased

## Personal Dashboards (StartSharp Enterprise)

Your users can now make dashboards of their own, without managing the shared ones. Give them the new `Dashboards:Personal` permission, and
they can start from scratch or use **Copy to my dashboards** on a shared dashboard, change the copy as they like, and make it their home
page. Nobody else sees it.

![Your dashboards and the shared ones](../startsharp/features/img/dashboards-personal.webp)

A copy never shows more than the user can already see: the widgets whose dataset they can't view are left out. Set the new **Copy
Permission** of a shared dashboard to choose who can copy it, or leave it empty for everyone who can view it. See
[Personal Dashboards](../startsharp/features/dashboards.md#personal-dashboards).

Managers can turn their own dashboard into a shared one with **Share…**. The dialog tells which widgets need another permission than the
one you choose, so nobody gets a dashboard with empty widgets by surprise.

![Sharing a personal dashboard](../startsharp/features/img/dashboards-share.webp)

The dashboards of deleted users are removed by a new background job, once a day.

Nobody has the new permission by default. If you use these in your own code, two things are different now:

- The names of the shared dashboards are still unique, but this is checked when a dashboard is saved and not by an index of the database,
  as two users can have dashboards with the same name.
- `DashboardPage.CanView` refuses a personal dashboard, as it doesn't know the user. Use the new `DashboardAccess` class instead.

## Widget Catalog (StartSharp Enterprise)

Design a widget once and use it in many dashboards. Click the new bookmark button of a widget while you edit the layout to save it to the
catalog, and **Add Widget** offers it for every dashboard, with a search box and categories.

![Adding a widget from the catalog](../startsharp/features/img/dashboards-add-widget.webp)

Together with the personal dashboards, your users can build their own page from ready widgets without knowing the datasets behind them.
They only see the widgets whose data they can view. A dashboard gets its own copy, so changing the catalog never breaks one, and when the
widget needs a filter the dashboard doesn't have, you can add it with one click.

You can also design a widget right in the catalog, with a live preview of its data, options, filters and size:

![A widget of the catalog with its preview](../startsharp/features/img/dashboards-catalog-widget.webp)

When you improve a widget in the catalog, its copies get an update button in the designer, so you decide for each dashboard. Select widgets
on the **Widget Catalog** page to export them with their datasets, and import them on another site. See
[Widget Catalog](../startsharp/features/dashboards.md#widget-catalog).

## Dashboards in Dialogs (StartSharp Enterprise)

Show a dashboard right where your users work: the sales of a customer are now a tab of the *Customer* dialog, with the customer already
selected. You set it on the dashboard, in the new **Show in Dialogs** tab of its properties, without any code.

![The sales of a customer in a tab of its dialog](../startsharp/features/img/dashboards-dialog-tab.webp)

Prefer a link? Add a button or a menu item that opens the page of the dashboard, filtered by the record. Only the users who can view the
dashboard see them. To ship a link with your application, put it on the row instead:

```cs
[DashboardLink("customer-details", "Customer", nameof(CustomerID), Title = "Sales")]
```

In an existing project, call `DashboardRecordAddon.register()` in `dialogaddons-init.ts` for the tabs. See
[Dashboards in Dialogs](../startsharp/features/dashboards.md#dashboards-in-dialogs).

## Download the Data of a Dashboard Widget (StartSharp Enterprise)

Point at a chart, list, funnel or activity feed and use the new **…** button to download what it shows as Excel or CSV, or a chart as an
image. A table opens the export dialog of the grids, and downloads all the filtered rows.

![The menu of a widget](../startsharp/features/img/dashboards-download.webp)

The Excel file also tells which dashboard, filters and time it is from, so it still makes sense in a month. Only the dashboard managers
have the menu by default: set `DownloadPermission` in the `Dashboards` section to give it to others, or turn on **Hide Download** for a
widget. See [Downloading the Data of a Widget](../startsharp/features/dashboards.md#downloading-the-data-of-a-widget).

## Move Dashboards Between Sites (StartSharp Enterprise)

Design your dashboards in development and move them to production with a file. **Export** gives you a JSON file with the dashboards and the
datasets they use, and **Import** on the other site shows what is new or changed, with the difference of each query, before anything is saved.

![Importing dashboards from a file](../startsharp/features/img/dashboards-import.webp)

It is safe for a live site: permissions that are set there are never changed, only empty ones are filled from the file, and you confirm
before anything is replaced. You can also leave the datasets out, and move only the dashboards. See
[Moving Dashboards to Another Site](../startsharp/features/dashboards.md#moving-dashboards-to-another-site).

## Column Groups in Grids

Give several columns of a grid a common header, e.g. the months under their quarters and years. Groups can be nested, and their headers
follow the columns when you resize, reorder, hide or pin them.

![Months under their quarters and years](../grids/img/column-groups.webp)

In a `Columns.cs` file, all it takes is an attribute on the columns:

```cs
[ColumnGroup("Shipping"), DisplayText("City")]
public string ShipCity { get; set; }
```

![Dates and shipping columns under their groups](../grids/img/column-groups-attribute.webp)

In code, define nested columns with the `TreeColumns` class of SleekGrid, or set the `headerGroups` of a column. See
[Column Groups](../grids/appearance.md#column-groups) and the new *Column Groups* pages under *Samples / Grid Display* and *Samples / SleekGrid / Frozen & Grouped Columns*.

## Pivot Grid (StartSharp Business and Enterprise)

Summarize the records of any list service by rows and columns, e.g. the sales by category and quarter. Users drag the fields to other
parts to look at the same data in another way, and find their fields as they left them on their next visit.

![The sales by category and quarter, with the list of the fields](../startsharp/features/img/pivot-grid.webp)

They can filter, sort by any column, show percentages instead of the values, click a value to see the records behind it, and export it to Excel
or CSV. The records are grouped in the database, so it also works for large tables, and there is nothing to write on the server:

```tsx
gridPageInit(PivotGrid, {
    columnsKey: SalesPivotColumns.columnsKey,
    service: OrderDetailService.Methods.List,
    layout: {
        rows: [{ field: "ProductCategoryName" }],
        columns: [{ field: "OrderDate", interval: DateGroupInterval.Quarter }],
        values: [{ field: "LineTotal" }]
    }
});
```

See [Pivot Grid](../startsharp/features/pivot-grid.md) and the new *Pivot Grid* page under *Samples / Grid Display*.

### Pivot Widget for Dashboards (StartSharp Enterprise)

Put a pivot on any dashboard without code: select a dataset, and drag its fields to the rows, columns and values. You can also arrange it right
on the dashboard, over your real data.

![Revenue by category and quarter, with the list of the fields](../startsharp/features/img/dashboards-pivot.webp)

Your viewers can rearrange it for themselves, with the fields you allow, and find it as they left it on their next visit. They click a value to see the
rows behind it. See [Pivot Widget](../startsharp/features/dashboards.md#pivot-widget), and the new *Northwind Sales Analysis* sample dashboard.

`Serenity.Pro.Dashboards` now references `Serenity.Pro.BusinessExtensions`, which has the grid. If your project has dashboards but not the AI
assistant, add `"AIAssistant": false` to the `FeatureToggles` section of `appsettings.json`, so that the table of the assistant is not created.

## Colors by Value (StartSharp)

See what needs attention at a glance: add **Color Rules** to a table, pivot or number widget of a dashboard, e.g. less than 10 in red and less than
25 in amber. There is no CSS to write, and the colors are readable in every theme, light or dark.

![A number card and a table with colors](../startsharp/features/img/dashboards-colors.webp)

Want to compare with another column? Let the query decide: a column named `UnitsInStock_tone` with the value `danger` colors *UnitsInStock*, and
`Row_tone` colors the whole row. See [Colors](../startsharp/features/dashboards.md#colors), and the new *Northwind Inventory* sample dashboard.

The same colors work in your own grids with the new `getToneClass`, and in the `PivotGrid` with `toneRules`. See
[Coloring Rows and Cells](../grids/appearance.md#coloring-rows-and-cells).

## Check Marks for Booleans in Grids

The booleans of a grid looked like checkboxes you could click, even where you can't change them. Now they are check marks, and only the cells
that can be edited have a checkbox. An empty cell means *No*, which its tooltip tells too.

There is nothing to do for most columns. If your own click handler changes the value of a column, without inline editing, add
`[CheckboxFormatter(ShowCheckbox = true)]` to it to keep the checkbox. See [Checkbox Formatter](../grids/formatter_types.md#checkbox-formatter).

## Saved Report Views (StartSharp)

Users can save the parameters of a structured report with a name, e.g. *Beverages this month*, and run the report with them again from the
new **Views** button. The views are kept for each user, on any browser. A period like *This Month* stays as it is, so the view is always
for the current month. The reports page has it without a change in your code. See [Saved Views](../services/reporting.md#saved-views).

![The saved views of a report](../services/img/report-saved-views.webp)

## Shorter Dashboard Widget Options (StartSharp Enterprise)

The option dialogs of the dashboard widgets have two or three options in a row now, so even the ones of a chart fit on the screen. The
*Aggregate* of a number is next to its *Value Column*, as you usually choose them together.

## The Days of a Report Period (StartSharp)

A structured report that runs for a period like *This Month* now shows its days too, e.g. "Period: This Month (12/1/2026 - 12/31/2026)",
on the page, in the printout and in the PDF. A scheduled report still runs for the current period every time, and its email shows the
days of that run, so you can tell the December email from the January one. A file you download from the page is for the days on the screen,
even if the month changes before you click. The *Recently run* list of the reports page has the captions of the parameters and the days of
each run too, and clicking a run opens the report for the same days again. The reports of the Work Log and the samples do this already;
see [Date Ranges](../services/reporting.md#date-ranges) for your own reports.

## Exports in the Audit Log (StartSharp)

The audit log now has the exports: who exported which list or report, when, and in which format, also when the export was denied. It
covers the grids, the reports, the scheduled reports and the files of your own service endpoints, without a change in your code. See
[Exports](../startsharp/features/data-audit-log.md#exports).

## Which Reports Can Be Scheduled (StartSharp)

A report can have its own permission for scheduling, with `SchedulePermission` of the `[Report]` attribute, or no one can schedule it with
`SpecialPermissionKeys.Deny`. Decide in code with an `IReportSchedulePolicy`, e.g. for reports that need an approval, or turn scheduling
off completely with `AddStructuredReports(enableScheduling: false)`. See
[Scheduled Reports](../startsharp/features/background-pdf-reports.md#choosing-the-reports-that-can-be-scheduled).

## Find the Sample You Need

All the samples are now in one **Samples** menu, arranged by what you want to do, e.g. *Editors* or *Grid Data & Actions*, instead of the
*Basic Samples*, *Advanced Samples*, *Application Samples* and *UI Elements* menus. The new **All Samples** page lists them with a search
box and a sentence about each, and shows the ones added recently. Serene has the same menu with its own samples.

![The samples by topic, with a search box](../startsharp/features/img/samples.webp)

The samples about dialogs now open a record or a form right under their explanation, so you see the point without looking for it, and you
can go to the next sample without closing anything.

The samples about the same subject are in one page now, as tabs, e.g. *Filters*, *Lookups* or the ones for SleekGrid, or one after another, e.g. *Maps*, so there is less to look
through. The grids only have the columns they need, and each sample has source files of its own that you can copy.

Your links to the samples still work: the old addresses open the new ones. The samples of *Data Audit Log* and *Data Explorer* are gone, as both have pages of their own.

In an existing StartSharp project, change the names in `NavigationItems.cs` to keep the menu under *Demo Modules*:

```cs
[assembly: NavigationSection("MyProject/Demo Modules",
    Include = ["Northwind", "Samples", "Theme Samples"])]
```

## Bug Fixes

- Column titles of grids are not cut with `...` anymore when only the hidden menu button of the header was in their way. They use its
  room until you hover over the column (Pro.Extensions).
- Grids with `DraggableGroupingMixin` now open grouped by their `[GroupOrder]` columns, in that order. The attribute only worked for users who
  already had saved settings. If one of your grids has it, it opens grouped from now on (Pro.Extensions).
- Two users who save their timesheets or switch their timers at the same moment no longer get a deadlock error on SQL Server. These saves
  of the Work Log wait for each other now (Pro.Apps).
- `Esc` cancels a drag with the mouse on the timeline of the Work Log too. It only worked when the timeline had the focus (Pro.Apps).
- A work log that you move on the timeline with the arrow keys stays on its day when you go to another week right after it. It could move
  to the other week (Pro.Apps).
