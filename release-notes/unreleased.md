# Unreleased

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
