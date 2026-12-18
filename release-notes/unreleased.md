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

## Download the Data of a Dashboard Widget (StartSharp Enterprise)

Point at a chart, list, funnel or activity feed and use the new **…** button to download what it shows as Excel or CSV, or a chart as an
image. A table opens the export dialog of the grids, and downloads all the filtered rows.

![The menu of a widget](../startsharp/features/img/dashboards-download.webp)

The Excel file also tells which dashboard, filters and time it is from, so it still makes sense in a month. Only the dashboard managers
have the menu by default: set `DownloadPermission` in the `Dashboards` section to give it to others, or turn on **Hide Download** for a
widget. See [Downloading the Data of a Widget](../startsharp/features/dashboards.md#downloading-the-data-of-a-widget).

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

## Bug Fixes

- Two users who save their timesheets or switch their timers at the same moment no longer get a deadlock error on SQL Server. These saves
  of the Work Log wait for each other now (Pro.Apps).
- `Esc` cancels a drag with the mouse on the timeline of the Work Log too. It only worked when the timeline had the focus (Pro.Apps).
- A work log that you move on the timeline with the arrow keys stays on its day when you go to another week right after it. It could move
  to the other week (Pro.Apps).
