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
- **Lists** and **funnels**: ranked and staged data at a glance.
- **Activity feeds**: the latest events, with icons, dates and links.
- **Text** (Markdown) and **Links** widgets: explanations, instructions and shortcuts.

Charts and numbers can **aggregate in the database** (sum, count, average, minimum, maximum), group dates by hour, day, week, month, quarter or year, and keep only the top groups. Totals are always computed from all the data, not just the rows that were loaded.

### Downloading the Data of a Widget

![The menu of a widget](img/dashboards-download.webp)

Managers can download what a widget shows from the `…` button at its top right corner, which appears when they point at the widget, and is always there on a touch screen:

- A **chart**, **list**, **funnel** or **activity feed** downloads what it displays as an Excel or CSV file, with the same titles and labels. A chart can also be downloaded as an image.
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

## Personal Dashboards

![Your dashboards and the shared ones](img/dashboards-personal.webp)

Users with the `Dashboards:Personal` permission can have dashboards of their own, which nobody else sees, without managing the shared ones:

- The **Dashboards** page lists them under **Your dashboards**, above the shared ones.
- **New dashboard** creates one, from scratch or from another dashboard, and *My Home Page* opens it when they sign in.
- **Copy to my dashboards** in the menu of a shared dashboard makes a copy they can change. The copy doesn't follow later changes of the shared one.
- **Start from a template**, at the end of the page, has the shared dashboards that are marked as a template and that they can copy.
- They design it like any other dashboard, with the widgets and the datasets they have the permission to view.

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
- **Row-level filters.** A rule can limit the rows of a table for everyone — for example to the current user's records with `CURRENT_USER_ID` — and the filter applies wherever that table is used, including inside joins.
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
- `CommandTimeout` and `MaxRows` (per key or globally under `SqlDataConnector`) bound how much a single request may do.

The module uses these permissions:

| Permission | Purpose |
| --- | --- |
| `Dashboards:Management` | Create, edit and delete the shared dashboards |
| `Dashboards:Personal` | Have [personal dashboards](#personal-dashboards), which the managers can without it |
| `Dashboards:ManagePersonal` | List, open and delete the personal dashboards of other users, and create shared copies of them, together with `Dashboards:Management` |
| `DataSources:Management` | Create, edit and delete connections and datasets |
| `DataSources:TransientGranting` | Save a dataset that grants permissions while it runs |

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

The StartSharp demo comes with four sample dashboards built on the Northwind database, which together show most of the features:

- **Northwind Sales**: revenue trends, sales by category, employee and country, top products, and filters that the charts themselves can set.
- **Sales Performance**: KPIs with trends against the previous period, a category comparison radar, top customers and employee rankings.
- **Operations**: shipping performance, orders waiting to ship, freight by shipper.
- **Customer Details**: everything about a single customer, reachable with one click from any other dashboard. It is not in the navigation menu, as it needs a customer to show anything.

![Customer Details dashboard](img/dashboards-customer-details.png)

The sample dashboards and their datasets are migrations tagged `Dashboards`, so they are created only when sample data is requested.

## Source Code

Dashboards and DataSources live in the enterprise features of the StartSharp repository:

[Dashboards Source and Documentation](https://github.com/serenity-premium/startsharp/tree/master/enterprise-features/src/dashboards)

Please ensure that you are logged in to GitHub and have the necessary repository access to view the contents of this folder.
