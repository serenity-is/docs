# Scheduled Reports

Users can have a report sent by email on a schedule, e.g. the sales of the last month on the first day of each month. The
reports of the Reports page need no code for it. For any other report, write a background job that renders and sends it.

## Scheduling a Report

The **Schedule** button of a report on the Reports page opens a dialog with the parameters the report was last run with, when to
send it, to whom, the files to attach (PDF, Excel and CSV) and the subject:

![The schedule dialog of a report](../../release-notes/img/10.10.0/scheduled-report-dialog.png)

- A date range like *last month* follows the date of each run, in the time zone of the schedule.
- The email has the files, the key figures of the report, the number of its rows, and a link that opens it on the page with the same
  parameters, for the days of that run. For the link, set the address of the site in the `EnvironmentSettings:SiteExternalUrl` setting.
- Users find their scheduled reports under **My schedules** on the Reports page, where they can change, turn off or delete them,
  or send them now.
- Administrators see the runs on the [Background Jobs](background-task-system.md) page.

A scheduled report runs with the permissions of the user who scheduled it, which are checked at every run, so it can't send more
than that user can see.

If you rename or remove a parameter of a report, the schedules that have a value for it fail, as the report would run without that
filter. Their owners see which parameter it is, and can open the report from the schedule and save it again.

If your report finds the current day itself, use `CurrentDay.Today` instead of `DateTime.Today`. It is the day in the time zone of the
schedule. `DateRangeValue.Parse` already uses it.

### Turning It On

```cs
services.AddStructuredReports();

services.AddBackgroundJobs()
    .AddBackgroundJobStore();
```

The **Schedule** button needs both the structured reports and the store of the background jobs, and `BackgroundJobs:Enabled` has to
be true for the reports to be sent. See [Structured Reports](../../services/reporting.md#structured-reports) for how to write the
reports of the page.

### Permissions and Limits

| Permission | What it allows |
| --- | --- |
| `Reports:Schedule` | Scheduling the reports the user can run. |
| `Reports:ScheduleForOthers` | Sending them to other addresses than the user's own. |
| `Reports:ScheduleUnlimited` | Scheduling without the limits below. |

The limits are in the `ReportSchedules` section of `appsettings.json`:

```json
{
  "ReportSchedules": {
    "MaxRecipients": 20,
    "MaxSchedulesPerUser": 10,
    "MinIntervalMinutes": 60
  }
}
```

The values above are the defaults: a schedule has at most 20 recipients, a user has at most 10 schedules, and a report is sent at
most once in 60 minutes.

### Choosing the Reports That Can Be Scheduled

By default, a user with the `Reports:Schedule` permission can schedule every structured report they can run. To limit a report,
set its `SchedulePermission`, which the user then needs too:

```cs
// only for the users with this permission
[Report("Northwind.SalesByPeriod", SchedulePermission = "Northwind:ScheduleSales")]

// for no one, also not for the super administrators
[Report("Northwind.SalesByPeriod", SchedulePermission = SpecialPermissionKeys.Deny)]
```

To decide in code, e.g. with a list of approved reports, derive from `ReportSchedulePolicy`, and register it as a singleton before
`AddStructuredReports`:

```cs
public class ApprovedReportsPolicy(IPermissionService permissions, IApprovedReports approved)
    : ReportSchedulePolicy(permissions)
{
    public override bool CanSchedule(ReportRegistry.Report report) =>
        approved.Contains(report.Key) && base.CanSchedule(report);
}

services.AddSingleton<IReportSchedulePolicy, ApprovedReportsPolicy>();
services.AddStructuredReports();
```

`base.CanSchedule` checks the `SchedulePermission` of the report. Leave it out to allow a report whatever its attribute says.

A report that can't be scheduled has no **Schedule** button, and saving a schedule for it is rejected. The policy is also asked
before each run, as the owner of the schedule. So when an approval is withdrawn, or the owner loses the permission, the schedules
of the report fail instead of sending it, and their owners can still delete them. This is also true for a schedule that you
create in code.

To turn off scheduling for all reports, leave its job out:

```cs
services.AddStructuredReports(enableScheduling: false);
```

The reports still run on the page. The schedules that were saved before are kept, but not run.

## Sending a PDF from Your Own Job

A report with its own design, e.g. an invoice, is rendered to PDF in a [background job](background-task-system.md). This one
sends the orders that were shipped the day before, every night at 01:30:

```cs
public class ShippedOrdersJob(ISqlConnections connections, IReportFactory reportFactory,
    IReportRenderer reportRenderer, IEmailSender emailSender) : BackgroundJob
{
    public override string Title => "Shipped orders";
    public override JobSchedule DefaultSchedule => JobSchedule.DailyAt(1, 30);

    public override async Task ExecuteAsync(BackgroundJobContext context, CancellationToken cancellationToken)
    {
        var fld = OrderRow.Fields;
        using var connection = connections.NewFor<OrderRow>();
        var orders = connection.List<OrderRow>(q => q
            .Select(fld.OrderID)
            .Where(fld.ShippedDate >= DateTime.Today.AddDays(-1) &
                fld.ShippedDate < DateTime.Today));

        if (orders.Count == 0)
            return;

        var body = new BodyBuilder { HtmlBody = "<p>The orders shipped yesterday are attached.</p>" };
        foreach (var order in orders)
        {
            var options = new ReportRenderOptions
            {
                ReportKey = "Northwind.OrderDetail",
                ReportParams = JSON.Stringify(new { order.OrderID }),
                ExportFormat = "pdf"
            };

            var report = reportFactory.Create(options.ReportKey, options.ReportParams);
            var pdf = await reportRenderer.RenderAsync(report, options, cancellationToken);
            body.Attachments.Add($"Order_{order.OrderID}.pdf", pdf.ContentBytes!,
                new ContentType("application", "pdf"));
        }

        var message = new MimeMessage { Subject = "Shipped orders", Body = body.ToMessageBody() };
        message.To.Add(MailboxAddress.Parse("shipping@example.com"));
        emailSender.Send(message, new EmailSendOptions { Purpose = "ShippedOrders" });

        context.Message = $"{orders.Count} orders";
    }
}
```

```cs
services.AddBackgroundJob<ShippedOrdersJob>();
```

- A job runs without a user, and `Create` checks the permission of the report. So choose a user who has it in the *Runs as* field
  of the schedule, on the Background Jobs page, see [Running as a User](background-task-system.md#running-as-a-user).
- With `AddPuppeteerHtmlToPdf()`, as in the template, the page of the report is rendered inside the application, so it needs no
  address of the site, see [PuppeteerHtmlToPdf](../../services/reporting.md#puppeteerhtmltopdf-startsharp).
- With the [email queue](batch-mail-queue.md), the email is stored and sent in the background, and tried again when the mail
  server is down.
