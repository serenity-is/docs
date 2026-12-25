# Dashboards

**Dashboards** lets authorized users design interactive dashboards in the browser, on top of your own application data. They pick widgets, place and resize them on a grid, connect each one to a dataset, add filters, and save — without writing code or redeploying the application.

**DataSources** is the layer underneath: it defines *connections* and *datasets* (named, reusable queries over your data) and runs them with the permissions of the person viewing the dashboard.

The two are separate on purpose. A dataset is written once, secured once and reused by any number of widgets and dashboards, and it is the foundation for other data features.

![Northwind Sales dashboard](img/dashboards-sales.png)

Dashboards is included in **StartSharp Enterprise**. It is an alternative to a hand-coded dashboard page (a developer is needed for every change) and to a separate BI product (another login, another permission model, data copied out of your database, and dashboards that cannot open your own screens).

Because it is part of the application, it shares everything the application already has:

- **Same users, same sign-in, same permissions.** A dashboard is visible to the users holding its permission, and a dataset returns data only to users allowed to read it.
- **Your data stays where it is.** Queries run live against your own databases, on your own servers.
- **Click through to real screens.** A click on a product in a chart opens the familiar *Product* dialog; a row in an orders table opens the *Order* dialog, where the user can act on it right away.
- **Reuse your business logic.** Datasets can read your **entities** and **list services**, so the rules you wrote in your rows and handlers keep applying.
- **Fits in naturally.** Dashboards appear in the application menu, follow your theme (including dark mode), support localization, and any dashboard can become the **home page** for everyone, for certain roles or for certain users. Users can also pick their own default.

## Widgets

![Widget types](img/dashboards-widgets.png)

- **Charts**: line, area, bar (stacked or horizontal), pie, doughnut, polar area, radar, scatter and bubble, with multiple series, target lines and a *compare with previous period* option.
- **Number cards**: KPIs with icons, colors, captions, "more" links and a **trend** against the previous period, shown as a line or bars. For values such as costs, a "lower is better" option makes a drop count as good news.
- **Gauges**: progress toward a target.
- **Tables**: full-featured grids with sorting, grouping, summaries, column formatters, pinned columns and links on any column. The *Table Style* option makes a table look like the other grids, or like a plain table, with lines between the rows or without. The columns are sized from their contents. They grow to fill the width of the widget, up to twice their widths, and shrink to what their values need, so a table scrolls only when it is too narrow for them. To keep a column at a width, resize it while you edit the layout, or set its *Width*; *Auto Size All Columns* in the header menu clears these widths. The *Keep Column Widths* option turns fitting off, and a viewer can toggle it from the header menu of a column. The widths a viewer sets and this choice are kept for the viewer, like the [settings of other grids](../../grids/persisting_settings.md), until *Reset All Settings*.
- **[Pivots](#pivot-widget)**: values summarized by rows and columns, e.g. the revenue by category and quarter, where viewers can drag the fields to other parts.
- **Lists** and **funnels**: ranked and staged data at a glance.
- **Activity feeds**: the latest events, with icons, dates and links.
- **Text** (Markdown) and **Links** widgets: explanations, instructions and shortcuts.

Charts and numbers can **aggregate in the database** (sum, count, average, minimum, maximum), group dates by hour, day, week, month, quarter or year, and keep only the top groups. Totals are always computed from all the data, not just the rows that were loaded.

### Pivot Widget

![Revenue by category and quarter, with the list of the fields](img/dashboards-pivot.webp)

The pivot widget shows a [pivot grid](pivot-grid.md) on a dashboard. Viewers can open the groups, sort by a column, and click a value to see the rows behind it. With **Fields** in the `…` menu of the widget they open the list of the fields, and drag them between the rows, columns, values and filters.

What a viewer rearranges is only for that viewer, and is kept for the next visit. **Reset Fields** in the same menu brings back the pivot you designed. Turn off *Remember Changes* to start from your design on every visit, or *Viewers Can Rearrange* to leave the list out. To invite them to try it, turn on *Show Fields*: the list is then beside the pivot from the start, when there is room for it.

To design one:

1. Add a *Pivot* widget and select its dataset. Its columns are listed under **Fields**.
2. Delete the fields that viewers shouldn't use, and set the titles and formats of the others. Viewers can only add the fields in this list.
3. Drag the fields to the rows, columns and values under **Layout**. Click a value for its summary, title, format and [colors](#colors).

You can also do the last step on the widget itself. While you edit the dashboard, its **Fields** button opens the same list over the real data, and your changes are saved with the dashboard.

Set *Top Rows* to show only the first rows, e.g. the top 10 customers. The totals are still of all the rows, and a note in the widget says so.

> The *Fields* list decides what the widget offers. It doesn't protect data: a user who can view the dataset can read its other columns too. Leave such columns out of the dataset instead.

The widget needs the `PivotGrid` feature of `Serenity.Pro.BusinessExtensions`, which is on by default. Before you turn it off, remove the pivots from your dashboards, as a dashboard with one can't be saved without the feature.

### Colors

![A number card and a table with colors](img/dashboards-colors.webp)

Make the values that need attention stand out in tables, pivots and number cards. Add **Color Rules** to a column of a table, to a value of a
pivot, or to a number widget, e.g. less than 10 is *Bad* and less than 25 is *Warning*. The first rule that matches gives the color, so put
the strictest one first.

- There are five colors: *Good*, *Warning*, *Bad*, *Info* and *Muted*. They follow the theme and its dark scheme, so they are always readable.
- *Color Text Only* leaves the background as it is.
- *Color Whole Row* colors the row of a table by the value of a column.
- A pivot doesn't color its subtotals and totals, as they are larger than the other values. Turn on *Color Totals* if you need it. For a value
  that is shown as a percentage, enter the limits as percentages, e.g. 25.
- A date limit is the whole day. An empty value only matches a rule with the *Empty* condition.

A rule compares a value with a fixed limit. To compare it with another column, let the dataset choose the color in a column of its own, with
the name of the column and `_tone`:

```sql
SELECT ProductName, UnitsInStock,
    CASE WHEN UnitsInStock < ReorderLevel THEN 'danger' END AS UnitsInStock_tone,
    CASE WHEN Discontinued = 1 THEN 'muted' END AS Row_tone
FROM Product
```

When you select the dataset in a table, such columns become the **Color Column** of their columns, and `Row_tone` becomes the
**Row Color Column** of the table. They are not shown themselves. You can select a column with another name too. The values are `ok`, `warn`,
`danger`, `info` and `muted`, or the Bootstrap names `success`, `warning` and `secondary`. A column with both rules and a color column uses
its rules first. A number widget has a color column too, when it shows a value of the first row.

In your own grids, use the same colors with [getToneClass](../../grids/appearance.md#coloring-rows-and-cells).

### Downloading the Data of a Widget

![The menu of a widget](img/dashboards-download.webp)

Managers can download what a widget shows from the `…` button at its top right corner, which appears when they point at the widget, and is always there on a touch screen:

- A **chart**, **list**, **funnel**, **pivot** or **activity feed** downloads what it displays as an Excel or CSV file, with the same titles and labels. A chart can also be downloaded as an image.
- A **table** opens the [export dialog](grid-export-dialog.md) of the grids, to choose the columns and the format. It downloads all the rows that the filters match, not only the page on the screen.

An Excel file has a second sheet with the name of the dashboard and the widget, the filters, and when the file was made. If a dataset has more rows than its [row limit](#configuration), the first ones are downloaded, and the dialog, the name of the file and that sheet say so.

To let other users download too, set `DownloadPermission` in the [configuration](#configuration). To leave the menu out of a single widget, turn on its **Hide Download** option. Each Excel or CSV download is an *Export* event in the [audit log](data-audit-log.md), with the code of the dataset. An image is made in the browser from what is on the screen, so it is not logged.

## Filters

![Dashboard filters](img/dashboard-filters.png)

Each dashboard defines its own filters, shown in its toolbar:

- **Date ranges** with presets such as *Last 30 Days* or *This Quarter*, which always follow today's date.
- **Lookups** over any dataset, for example categories, countries, employees or customers.
- Any other editor your application provides.

Each widget decides how a filter applies to it with a simple expression such as `OrderDate >= @Period.Start AND Category IN @Category`. A clause whose filter is empty is simply skipped, so the same widget works with or without a selection. A detail widget can also wait until the user picks a value — a customer, for example — and ask for it instead of loading everything.

Filter values are kept in the URL (`?f.Category=Beverages`), so a filtered view can be bookmarked or shared with a colleague.

## Click to Explore

Every chart, list, funnel and table can react to a click:

- **Set a filter**: click a category in *Revenue by Category*, and the whole dashboard narrows down to that category. The selection is highlighted, and clicking it again clears it.
- **Open a link**: go to another dashboard with the clicked value as its filter, for example from a top customer to the *Customer Details* dashboard.
- **Open a dialog**: open the entity dialog of the clicked row directly.

![Clicking Beverages in the doughnut chart filters the whole dashboard](img/dashboards-click-through.png)

## Designing a Dashboard

![Designing a dashboard](img/dashboards-design.png)

- Drag-and-drop layout on a responsive grid, with widgets that can be resized freely.
- Widget options in a dialog with sensible defaults, applied to the dashboard as soon as the dialog is saved.
- Table columns configured right from the grid header: hide, pin, sort, group, add or remove.
- A SQL editor with syntax highlighting and context-aware completion of entities, columns, joins and parameters.
- Save conflict detection, so two designers cannot overwrite each other's changes by accident.
- Duplicate a dashboard as a starting point, or start from scratch.
- A [widget catalog](#widget-catalog), to design a widget once and add it to many dashboards.

### Widget Catalog

![Adding a widget from the catalog](img/dashboards-add-widget.webp)

**Add Widget** lists the widgets of the catalog, which are ready to use, and then the empty ones of each type. Search by name, description or type, or pick a category.

To put a widget in the catalog, click the bookmark button in its title while you edit the layout. Give it a name, and a description and a category that help others choose it. It is saved as you see it, with its options and size, even if you don't save the dashboard afterwards.

The **Widget Catalog** page in the menu lists the widgets. Click **New Catalog Widget** there to design one without a dashboard, or open one to change it:

![A widget of the catalog with its preview](img/dashboards-catalog-widget.webp)

The preview shows the widget with its real data. Drag its corner to change the size, click **Options…** to change what it shows, and use the *Filters* tab for the filters it comes with. Try the filters in the preview too. Nothing is saved until you click **Save**. Use **Localization** to translate the name and the description, which the users see in the **Add Widget** dialog.

- **A dashboard gets a copy.** Change it as you like, the one in the catalog stays the same. Changing or deleting a widget in the catalog doesn't affect the dashboards that already have it.
- **Update a copy when you want.** When the catalog has newer options, the copy has an update button while you edit the layout. Click it to replace the options; the place and the size of the widget stay. If the copy was changed after it was added, you are asked first, as those changes are lost.
- **Filters come along.** When a widget uses a filter that the dashboard doesn't have, you are asked whether to add the filter too. If you choose *No*, the widget is added without the settings that use it.
- **Only the managers change the catalog,** but everyone who can design a dashboard can add widgets from it, also to a [personal dashboard](#personal-dashboards). They only see the widgets whose datasets they can view. Set the **Permission** of a widget to show it to fewer users.

A dataset that a widget of the catalog uses can't be deleted, like one that a shared dashboard uses.

## Personal Dashboards

![Your dashboards and the shared ones](img/dashboards-personal.webp)

Users with the `Dashboards:Personal` permission can have dashboards of their own, which nobody else sees, without managing the shared ones:

- The **Dashboards** page lists them under **Your dashboards**, above the shared ones.
- **New dashboard** creates one, from scratch or from another dashboard, and *My Home Page* opens it when they sign in.
- **Copy to my dashboards** in the menu of a shared dashboard makes a copy they can change. The copy doesn't follow later changes of the shared one.
- **Start from a template**, at the end of the page, has the shared dashboards that are marked as a template and that they can copy.
- They design it like any other dashboard, with the widgets and the datasets they have the permission to view, or with the ready ones of the [widget catalog](#widget-catalog).

Nobody has the permission by default, so nothing changes until you give it to a user or a role. The managers of the dashboards can have personal ones too.

**Copying never gives access to more data.** The widgets whose dataset the user can't view are left out of the copy, and the user is told how many. To stop the copies of a shared dashboard, or to allow them only for some users, set its **Copy Permission**:

| Copy Permission | Who can copy the dashboard |
| --- | --- |
| Empty (default) | Everyone who can view it and can have personal dashboards |
| A permission, e.g. `Sales:CopyDashboards` | The ones of them who also have that permission |
| `Dashboards:Management` | Only the managers |

The managers can always copy a dashboard, as they can change it anyway. The setting is about copies and not about the data: what a user can see is still decided by the permissions of the dashboard and its datasets.

**Managers don't see the personal dashboards of others.** When a dataset they delete is used by some, they only see how many, and can delete it anyway. The widgets that used it then ask for another dataset, and the rest of those dashboards keeps working. A shared dashboard that uses the dataset still prevents deleting it. Give `Dashboards:ManagePersonal` to the managers who should also list, open and delete the personal dashboards of the users. They can't edit them.

### Sharing a Personal Dashboard

![Sharing a personal dashboard](img/dashboards-share.webp)

A manager can prepare a dashboard as a personal one, and share it when it is ready. **Share…** in its menu asks for its name, code, category and permissions, and makes the same dashboard a shared one:

- Nobody loses anything: its widgets and history stay, and it stays the home page of the manager if it was.
- Its address has the new code, so the old address doesn't work anymore.
- The dialog lists the widgets and filters whose data needs another permission than the one you choose. You can share it anyway. The viewers without that permission don't see the data of those widgets.

A shared dashboard can't be made personal again, but you can copy it to your dashboards.

Managers who also have `Dashboards:ManagePersonal` see **Copy as shared…** in the menu of a dashboard of another user. It creates a separate shared dashboard, and the user keeps theirs.

### Deleted Users

The **Personal dashboard cleanup** background job deletes the personal dashboards of the users who are deleted, once a day. The ones of disabled users are kept. Until it runs, a manager can still save one with *Copy as shared…*.

You don't need to register the job. It only runs when the background jobs are enabled, and it deletes nothing if your application has no `IUserListService` or `IUserRetrieveService`, as it can't tell who is deleted then. Turn it off or change its time on the *Background Jobs* page.

## Dashboards in Dialogs

![The sales of a customer in a tab of its dialog](img/dashboards-dialog-tab.webp)

Show a dashboard about a record right where your users work with it, for example the sales of a customer as a tab of the *Customer* dialog. There is no code to write:

1. Give the dashboard a filter for the record, e.g. `Customer`, and use it in its widgets.
2. Open **Dashboard Properties**, and click **Add to Dialog** in the *Show in Dialogs* tab.
3. Select the dialog, e.g. *Customers*, and the field that each filter gets its value from. A field like `CustomerID` is suggested for a `Customer` filter.
4. Choose how to show it, and save:

| Show As | In the dialog |
| --- | --- |
| Tab | The widgets of the dashboard, with the data of the open record |
| Button | A button in the toolbar that opens the page of the dashboard, filtered by the record |
| Menu Item | The same in the actions menu of the dialog |

The title is the name of the dashboard unless you enter another one. Translate it with **Localization**, or select a text key whose translations your application already has.

You can add the same dialog more than once, e.g. for a tab and a menu item, and other dialogs too.

In a tab, the filters that get their values from the record are not shown and can't be changed. The other filters are still there. The tab loads when it is opened for the first time, and follows the dialog when you go to the next record. A new record doesn't have it until it is saved.

Some widgets only make sense with a filter the user can see, like a text that says "Select a customer at the top". Select that filter in the **Visible When Filter Is Visible** option of the widget, and it disappears from the tab of a customer along with the filter, while the page of the dashboard still has it. The widget is also hidden when the dashboard itself hides the filter. You always see all the widgets while editing the layout, where a crossed-out eye marks the ones with this option.

Only the users who can view the dashboard see the tab or the link. Refresh the page after you change these settings, as the dialogs ask for them once per page.

> **The value of the record is not a security limit.** It is there for convenience: a user who can view a dataset can also ask for the data of another record with a service call. To limit the rows a user can read, use the permission of the dataset or the [row-level filters](#security) of the connection.

### Linking a Dashboard in Code

You can also link a dashboard to a row of your project with the `[DashboardLink]` attribute of Serenity.Pro.Extensions. The link comes with your application then, and nobody has to set it on each site:

```cs
[DashboardLink("customer-details", "Customer", nameof(CustomerID), Title = "Sales")]
[DashboardLink("customer-details", "Customer", nameof(CustomerID), Placement = DialogAddonPlacements.Menu)]
public sealed partial class CustomerRow : Row<CustomerRow.RowFields>
```

The first value is the code of the dashboard. After it come the filters, each followed by the property that it gets its value from, and there must be at least one. `Placement` is a tab by default, `Title` can be a local text key, and `NewTab = false` opens a link in the same browser tab.

The dashboard itself is still made on the site, and only the users who can view it see the link. If there is no dashboard with the code, or it doesn't have the filter, the dialog simply doesn't show it. An attribute with a mistake, e.g. a property that the row doesn't have, is in the log as a warning. When the same dialog is also in the *Show in Dialogs* tab of the dashboard with the same **Show As**, that one is used, so a site can change what the code has.

### On Your Own Pages

A page that shows a record without a dialog can have the same tabs. See how it gets them in [Dialog Addons](../../dialogs/dialog-addons.md); the *Customers* page of the samples does it in `ProCustomerDetails.tsx`.

### Existing Projects

In a project created before this version, register the component of the tabs in `Modules/Common/script-init/dialogaddons-init.ts`. See [Dialog Addons](../../dialogs/dialog-addons.md) if you don't have this file.

```ts
import { DashboardRecordAddon } from "@serenity-is/pro.dashboards";

DashboardRecordAddon.register();
```

## Moving Dashboards to Another Site

You can design your dashboards in development, and move them to production with a file. It needs the `Dashboards:Management` permission on both sites, and it is for the shared dashboards. [Share](#sharing-a-personal-dashboard) a personal one first.

### Export

Use **Export…** in the menu of a dashboard on the *All Dashboards* page, or select some in the management list and click **Export**. You get a JSON file with the dashboards and, unless you turn off **Include datasets**, the datasets they use.

To move widgets of the [catalog](#widget-catalog), select them on the *Widget Catalog* page and click **Export** there. They have a file of their own, as a dashboard doesn't need the catalog to work.

A dataset is only in the file if you have the `DataSources:Management` permission and the permission of the dataset itself. The ones that are left out are listed. The file has the queries of the datasets, but none of their data, and only the names of the connections, not their settings.

### Import

Click **Import** on one of these pages of the other site, and choose the file. Dashboards, widgets of the catalog and datasets are matched by their codes, and you see which ones are new, changed or the same. Nothing is saved before you click **Import** in the dialog:

![Importing dashboards from a file](img/dashboards-import.webp)

- Choose to **replace** a changed one, import it as a **copy** with another name and code, or **skip** it. You are asked to confirm before anything on the site is replaced.
- **Permissions that are set on the site are never changed.** Only an empty one is filled from the file. The dialog lists both. Check the ones that will be filled before you import: a dashboard or dataset with an empty **Permission** is only for the managers, so filling it lets more people in. An empty **Copy Permission** is the opposite, as everyone who can view the dashboard can copy it until it is set.
- The category, template flag, menu settings and [dialogs](#dashboards-in-dialogs) of a dashboard stay as they are on the site too, unless you tick the option to replace them.
- For a changed dataset you can see the difference of its query, and which other dashboards use it. Turn off **Include datasets** to leave the datasets of the site as they are.
- Select the connection of this site to use for each one in the file. Connections with the same code are selected for you.

Who a dashboard is the [default](#configuration) of is not in the file, as the users are different on each site.

## Datasets

![Dataset dialog](img/dashboards-dataset.png)

A dataset can read from:

- **Entities**: your Serenity rows, through their list handlers, with the permissions and behaviors you already defined.
- **Entity queries**: SQL-like queries over entities, with joins that follow foreign keys automatically (`LEFT JOIN o.CustomerID c`).
- **Tables and views** of any configured database connection, with an optional filter.
- **SQL queries**: a familiar SQL syntax, which is parsed, checked and rewritten for the target database. The same query works on SQL Server, PostgreSQL, MySQL, SQLite, Oracle and Firebird.
- **List services**: any of your existing `List` endpoints, executed in-process through the full ASP.NET Core pipeline.
- **JSON**: static data for samples and small lookup lists.

Datasets can declare **parameters** with types, defaults and editors. Each widget can bind a parameter to a fixed value, to a dashboard filter, or show it as an editor on the widget itself. A dataset's preview shows its results right in the designer.

## Security

A dashboard system that runs queries against your production database has to be secure by default:

- **Off until you turn it on.** Table and SQL access is disabled for every connection until an administrator enables it in configuration and decides who may author datasets.
- **No raw SQL ever reaches your database.** Every query is parsed into a syntax tree, validated and written out again by the server. Only `SELECT` statements are possible, and every value is sent as a bound parameter, never concatenated into the SQL text.
- **Access rules per connection.** Administrators decide with `Allow`, `Deny` and `Protect` rules which tables and columns can be used, and which permission each one requires. `Deny` always wins.
- **Sensitive data is protected out of the box.** User tables, password hashes, tokens and similar columns are excluded by default. Wildcards never reach them, so only an explicit, intentional rule can expose them.
- **Row-level filters.** A rule can limit the rows of a table for everyone — for example to the current user's records with `CURRENT_USER_ID` — and the filter applies wherever that table is used, including inside joins. A view needs its own rules, as the ones of its tables don't apply to it.
- **Viewers see only what they may see.** Datasets run with the **viewer's** permissions, not the designer's. Each dataset has its own permission, entity sources keep their row and field permissions, and list services run with full authorization checks. A column the viewer cannot read simply isn't there.
- **Controlled privilege grants.** When a dataset must show summary data its viewers cannot read directly, an authorized designer can attach a *transient grant*. It is limited to that dataset and to permissions the designer already holds.
- **Guard rails.** Per-connection command timeouts and row limits keep a careless query from hurting the database. Filter expressions sent from the browser cannot contain subqueries or functions, so they cannot be used to probe other tables.

## Configuration

Table and SQL access is opt-in per connection key. The keys listed under `DataSources:SqlDataConnector:ConnectionKeys` are the ones the data sources may use, and each one states the permission required to use it and what it may read:

```json
{
  "DataSources": {
    "SqlDataConnector": {
      "ConnectionKeys": {
        "Northwind": {
          "Permission": "Northwind:General",
          "Tables": {
            "Permission": "Administration:General",
            "Rules": [ { "Deny": "dbo.Customers(Phone, Fax)" } ]
          },
          "Entities": { "Permission": "Northwind:General" }
        }
      }
    }
  }
}
```

- `Permission` is required for a key to be listed at all. `?` means any authenticated user and `*` means everyone, including anonymous visitors.
- `Tables` controls the table/view and SQL data sources; `Entities` controls the entity and entity-query data sources. Both are off unless their permission is set.
- `CommandTimeout`, `MaxRows` and `MaxResultBytes` (per key or globally under `SqlDataConnector`) bound how much a single request may do.
  `MaxResultBytes` is 100 MB by default. Raise it too if you raised `MaxRows` for large results.

A rule applies only to the object it names. A view is an object of its own, so if you deny a table or some of its columns, or limit its rows with a filter, add rules for the views that read it too, or deny them.

A dashboard can have up to 500 widgets and 100 filters, a personal one also up to 1 MB of settings, and a JSON dataset up to 10,000 rows and one million cells.

The module uses these permissions:

| Permission | Purpose |
| --- | --- |
| `Dashboards:Management` | Create, edit and delete the shared dashboards, and the widgets of the catalog |
| `Dashboards:Personal` | Have [personal dashboards](#personal-dashboards), which the managers can without it |
| `Dashboards:ManagePersonal` | List, open and delete the personal dashboards of other users, and create shared copies of them, together with `Dashboards:Management` |
| `DataSources:Management` | Create, edit and delete connections and datasets |
| `DataSources:TransientGranting` | Save a dataset that grants permissions while it runs |

Each dashboard and dataset also has a **Permission** of its own. It can be a permission key, a role such as `Role:Sales`, `?` for every signed-in user, or an expression such as `Sales:View|Reports:View`. If you leave it empty, only the managers can view it. Dashboards are only for users who signed in.

The `Dashboards` section controls designer defaults, such as which columns a widget offers when it is populated from a dataset (`SkipColumnsRegex`), and whether the site has a built-in dashboard of its own (`HasBuiltInDashboard`). Two of its settings are for the personal dashboards:

```json
{
  "Dashboards": {
    "MaxPersonalDashboards": 20,
    "PersonalAccessWithoutPermission": "ReadOnly"
  }
}
```

- `MaxPersonalDashboards` is how many a user can have.
- `PersonalAccessWithoutPermission` tells what happens to the dashboards of a user who loses the `Dashboards:Personal` permission. With `ReadOnly` they can still open and delete them, and with `Hidden` they can't see them until they get the permission back.

The *All Dashboards* link of the menu is for the users who can view at least one dashboard, can have personal ones, or manage them. `BrowsePermission` of the same section sets a permission for that page, its link and the *All Dashboards* item in the menu of a dashboard instead, e.g. `Dashboards:Management`, or `DENY` to have no such page.

`DownloadPermission` of the same section is the permission to [download the data of the widgets](#downloading-the-data-of-a-widget), which is `Dashboards:Management` by default. Set it to a permission of your own, to `?` for everyone who can view a dashboard, or to `DENY` for nobody:

```json
{
  "Dashboards": {
    "DownloadPermission": "Dashboards:Download"
  }
}
```

It decides who has the download menu. It doesn't hide data: a user who views a widget already gets its rows, so use the permission of the dataset for that.

### Menu Refresh in Existing Projects

Dashboards add their own items to the navigation menu, so the cached menu must be refreshed when a dashboard is saved. Projects created from the template already do this. In an existing project, add `NavigationCaching.ItemsGroupKey` to the group keys of the cached items in `NavigationModelFactory.cs`, or dashboard changes only appear in the menu after the cache expires or the application restarts:

```csharp
Items = cache.GetLocalStoreOnly("LeftNavigationModel:NavigationItems:" +
    (userAccessor.User?.GetIdentifier() ?? "-1"),
    TimeSpan.Zero,
    [UserPermissionRow.Fields.GenerationKey, NavigationCaching.ItemsGroupKey],
    () => NavigationHelper.GetNavigationItems(permissions, typeSource, serviceProvider,
        url => ToAbsolute(url)!))!
```

### Project Template

The StartSharp Enterprise project template includes Dashboards by default. Pass `-db false` to `dotnet new startsharp` (or clear the *Dashboards* checkbox in the Visual Studio project wizard) to leave it out of a new project.

## Sample Dashboards

The StartSharp demo comes with six sample dashboards built on the Northwind database, which together show most of the features:

- **Northwind Sales**: revenue trends, sales by category, employee and country, top products, a pivot of the revenue by category and quarter, and filters that the charts themselves can set.
- **Sales Analysis**: pivots of the same order lines: the top customers by year with the list of the fields open, and the shares of the categories by quarter and by employee, with the high and low ones colored.
- **Inventory**: products that are out of stock or below their reorder level, with colors in number cards, a table and a pivot, by rules and by the dataset.
- **Sales Performance**: KPIs with trends against the previous period, a category comparison radar, top customers and employee rankings.
- **Operations**: shipping performance, orders waiting to ship, freight by shipper.
- **Customer Details**: everything about a single customer, reachable with one click from any other dashboard. It is not in the navigation menu, as it needs a customer to show anything, but it is the *Analytics* tab of the *Customer* dialog, and of the customer selected on the *Customers* page.

![Customer Details dashboard](img/dashboards-customer-details.png)

The sample dashboards and their datasets are migrations tagged `Dashboards`, so they are created only when sample data is requested.

## Source Code

Dashboards and DataSources live in the enterprise features of the StartSharp repository:

[Dashboards Source and Documentation](https://github.com/serenity-premium/startsharp/tree/master/enterprise-features/src/dashboards)

Please ensure that you are logged in to GitHub and have the necessary repository access to view the contents of this folder.
