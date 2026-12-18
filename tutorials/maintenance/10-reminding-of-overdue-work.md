# Reminding of Overdue Work

The saved query of chapter 3 finds the overdue work orders, when someone looks. In this chapter the application looks by itself every
morning, and sends each technician a list.

## Writing the Job

StartSharp runs **background jobs** in the application, so you don't need a separate service. Create a `Jobs` folder in
`Modules/Maintenance/WorkOrder`, and `OverdueWorkOrdersJob.cs` in it:

<a id="overdue-work-orders-job-snippet"></a>
```csharp
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text;
using System.Web;

namespace MaintenanceTutorial.Maintenance;

public class OverdueWorkOrdersJob(ISqlConnections connections, IEmailSender emailSender,
    IOptionsMonitor<EnvironmentSettings> environment) : BackgroundJob
{
    public override string Title => "Overdue work orders";
    public override string Description => "Sends each technician a list of their overdue work orders.";
    public override JobSchedule DefaultSchedule => JobSchedule.DailyAt(7, 0);

    public override async Task ExecuteAsync(BackgroundJobContext context, CancellationToken cancellationToken)
    {
        var fld = WorkOrderRow.Fields;
        using var connection = connections.NewFor<WorkOrderRow>();
        var overdue = await connection.ListAsync<WorkOrderRow>(q => q
            .Select(fld.WorkOrderId, fld.Title, fld.DueDate, fld.EquipmentName, fld.AssignedUserId)
            .Where(fld.Status != (int)WorkOrderStatus.Completed &
                fld.DueDate < DateTime.Today &
                fld.AssignedUserId.IsNotNull())
            .OrderBy(fld.DueDate), cancellationToken);

        var emails = 0;
        foreach (var group in overdue.GroupBy(x => x.AssignedUserId))
        {
            var user = await connection.TryByIdAsync<Administration.UserRow>(group.Key!, cancellationToken);
            if (user?.IsActive != 1 || string.IsNullOrEmpty(user.Email))
            {
                context.Log.LogWarning("User {user} has overdue work orders, but can't get an email", group.Key);
                continue;
            }

            emailSender.Send(subject: $"You have {group.Count()} overdue work order(s)",
                body: GetBody(user, group), mailTo: user.Email);
            context.Log.LogInformation("{count} overdue work orders of {user}", group.Count(), user.Username);
            emails++;
        }

        if (emails > 0)
            context.Message = $"{emails} email(s)";
    }

    private string GetBody(Administration.UserRow user, IEnumerable<WorkOrderRow> workOrders)
    {
        var page = environment.CurrentValue.SiteExternalUrl?.TrimEnd('/') + "/Maintenance/WorkOrder#edit/";
        var body = new StringBuilder($"<p>Hello {HttpUtility.HtmlEncode(user.DisplayName)},</p>" +
            "<p>These work orders are past their due date:</p><ul>");

        foreach (var x in workOrders)
            body.Append($"<li><a href=\"{page}{x.WorkOrderId}\">{HttpUtility.HtmlEncode(x.Title)}</a>, " +
                $"{HttpUtility.HtmlEncode(x.EquipmentName)}, due {x.DueDate:yyyy-MM-dd}</li>");

        return body.Append("</ul>").ToString();
    }
}
```

- `DefaultSchedule` is when it runs, at 7 in the morning here. An administrator can change it on a page.
- The connection is opened with `NewFor`, as a job has no request that gives it one.
- What is written to `context.Log` is kept with the run, and `context.Message` is its result. You see both on the page below.
- The titles are encoded with `HtmlEncode`, as users type them, and the email is HTML.

Register the job in `Initialization/Startup.cs`, below the lines that add the background jobs:

```csharp
services.AddBackgroundJobs()
    .AddBackgroundJobStore();
services.AddBackgroundJob<Maintenance.OverdueWorkOrdersJob>();
```

<video alt="The file of the job is added in a Jobs folder, and the job is registered in Startup.cs" controls preload="metadata" poster="img/10-reminding-of-overdue-work/10a-writing-the-job-poster.webp" data-scene="img/10-reminding-of-overdue-work/10a-writing-the-job.scene.json">
  <source src="img/10-reminding-of-overdue-work/10a-writing-the-job.mp4" type="video/mp4" />
</video>

## Running It

Build and run the application, and prepare some data:

1. Open Kevin and Maria in *Administration / User Management*, and enter an email address for each, e.g. `maria@example.com`.
2. List the late work orders with the query *Overdue*, and assign them to Maria.

You don't need to wait until 7 o'clock:

1. Open *Administration / Background Jobs*. *Overdue work orders* is in the list, with its next run. If the next run and the buttons
   aren't there yet, click **Refresh** after a few seconds, as the application has just found the new job.
2. Click **Run now** in its row, and then **Yes**.

After a moment, its last run says *Succeeded*, with the message of the job: `1 email(s)`. The list below the jobs has all the latest runs.

<video alt="Run now starts the job on the Background Jobs page, and its last run says Succeeded" controls preload="metadata" poster="img/10-reminding-of-overdue-work/10b-running-it-poster.webp" data-scene="img/10-reminding-of-overdue-work/10b-running-it.scene.json">
  <source src="img/10-reminding-of-overdue-work/10b-running-it.mp4" type="video/mp4" />
</video>

## Where Is the Email?

No email has left your computer. `SmtpSettings` in `appsettings.json` has no mail server, but a `PickupPath`, so the emails are written to
the `App_Data/Mail` folder. Wait half a minute, as they go through a queue, and open the `.eml` file there with an email program:

> **You have 3 overdue work order(s)**
>
> Hello Maria Lopez,
>
> These work orders are past their due date: …

The links go to the work orders, with the address that you set in chapter 8. *Administration / Email Queue* lists the emails too:

![The email to Maria in the email queue](img/10-reminding-of-overdue-work/10-email-queue.webp)

In production, set the `Host` and the other values of `SmtpSettings`, and the same code sends real emails.

[Background Jobs](../../startsharp/features/background-task-system.md) explains the schedules, retries, and what happens with more than
one server.

Next: [A Dashboard for the Team](11-a-dashboard-for-the-team.md).
