# Work Log Module

The work log module keeps the hours your team spends on projects, and invoices them to customers. You can use it as it is, or as
a sample for a module of your own. It is in the *Work Log* menu.

## Logging Time

The *Work Logs* page has a timer at the top, and four views of the work logs: the timesheet, the entries and the timeline of a week
or a month, and the list of all the work logs. Users without an employee record only get the list.

Every work log has a start time and a duration. Times are kept in UTC and shown in the time zone of the browser, so a week and a day
are those of the user.

### The Timer

Choose a project, type the tasks, e.g. a ticket number, and what you are working on, then click **Start**. The bar shows the running
work log and its time until you click **Stop**. Starting another one stops the running one.

The timer rounds the times by a step, 5 minutes by default:

- **The start rounds down**, but never before the end of your previous work log. After a work log of 10:00 to 10:03, which is kept
  as 10:00 to 10:05, a timer started at 10:03 starts at 10:05.
- **The end rounds up**, and a work log is at least one step long. Stopped at 10:04, that one is 10:05 to 10:10.
- **What is kept is what is shown and billed.** The rounded times are the times of the work log, not only how it looks.
- **Continuing a work log.** Starting the same project, tasks and description right where your last work log ended, e.g. after a
  short stop, continues that work log instead of adding another one.

The step comes from the *Rounding Minutes* of the project, else of its customer, else from the *Work Log* settings.

### The Timer in the Header

The stopwatch in the header shows the running timer and its time on every page. Its popup stops it, or starts one of your recent
tasks again with one click; **New timer** opens the work logs page for anything else. The header, the work logs page and your
other tabs show the same timer: a change in one shows in the others at once. A change on another device shows within a minute,
or when you come back to the tab.

![The timer in the header, with its popup](../../release-notes/img/unreleased/worklog-header-timer.png)

The header has it for users with `WorkLog:Employee` or `WorkLog:Management`, and hides it for those without an employee record.
It is in `Views/Shared/_Sidebar.cshtml` of the template:

```cshtml
if (user && Serenity.Pro.WorkLog.WorkLogHeaderTimerHtmlExtensions.IsWorkLogHeaderTimerAvailable(Html))
{
<li>
    <button type="button" class="@prefix-link s-worklog-header-timer" title="...">
        <i class="@prefix-icon fa fa-stopwatch" aria-hidden="true"></i>
        <span class="s-worklog-header-timer-time" hidden></span>
    </button>
    @Serenity.Pro.WorkLog.WorkLogHeaderTimerHtmlExtensions.WorkLogHeaderTimerScript(Html)
</li>
}
```

Remove that block to leave the timer out of the header. The script is small and loads only for those users.

### The Timesheet

The timesheet has a row for each project and its tasks, and a column for each day of the week, with the hours of the work logs.
A click on a cell, or Enter, opens the work logs of that day for that row. Each line has a start time and a duration, and its end
is worked out, with *(+1)* when it is on the next day. Type the times as you like, e.g. `930`, `9:30` or `2pm`, and the durations
as `1:30`, `1.5` or `90m`. A new line starts where the last work log of the day ends.

**Add project or tasks** adds a row for a project that has no work logs yet this week. A new line is billable when its project is,
whatever the other work logs of the row are.

**This week** (or **This month**) is before **Week** and **Month**, so the arrows stay in place while you click through the weeks; it is
greyed out while the current week or month is shown.

**Month** next to **Week** shows the whole month, with a column for each week, e.g. *1-6* and *7-13*, as a column for each day would
be too narrow. A click on a cell opens the timesheet of that week, where you see and edit the days. The arrows move by a month in this
view, and the entries tab shows the work logs of the month.

![The month view of the timesheet, with a column for each week](../../release-notes/img/unreleased/worklog-month.png)

The work logs of the day are saved together, so moving one into the place of another in the same popup is no overlap.

### The Entries

The entries are the work logs of the week by day, with their times. A click opens the work log in its dialog. In the dialog, the
times are one row too: the date, the start, the duration and the end, each named under its box. Changing the duration moves the end,
and changing the end changes the duration.

### The Timeline

The timeline shows the week, or with **Month** the whole month, as a row for each day with the hours across, and a bar for each work
log in a color of its project. It shows the working day, 08:00 to 18:00, and more when a work log is earlier or later.

![The timeline of a week, with a bar for each work log](../../release-notes/img/unreleased/worklog-timeline.png)

- **Move** a work log by dragging it, also up or down to another day, and **change its times** by dragging one of its ends. The times
  are rounded to the rounding step while you drag, and shown over the bar with the duration, so you see them on a short one too. They
  are saved when you let go, as the timesheet saves them. Escape puts it back.
- **Add** a work log by dragging on an empty part of a day, by clicking there for an hour, or with the **+** of the day, which
  starts after its last work log. The work log dialog opens with those times, for the project and the tasks.
- A work log that would overlap another one turns red and isn't saved; you are told which one it overlaps.
- A click opens the work log. A running one, one on an issued invoice, and one that goes on after midnight only open, as they can't
  be moved here.
- With the keyboard, the bars are one tab stop: up and down pick a work log, left and right move it by a step, Shift with left and
  right changes its end, and Enter opens it. The change is saved after a short pause.
- On a touch screen, a swipe scrolls the page as usual; hold a bar or an empty part of a day for a moment to drag it.

The timesheet, the timeline, the entries and the timers list only the user's own work logs, also for a user who is a customer
user too and sees the customer's in **All Logs**. Your own lists can ask for the same with `OwnOnly` of `WorkLogListRequest`.

### All Logs

The list of all the work logs has a date range filter, *Last 30 Days* by default, and a *Customer* filter. Its search box is the query
bar of the other main lists, so you can type conditions such as a customer or a task, and save the filters you use often as a view.
Employees see their own work logs here, and managers everybody's, starting with their own.

### Overlaps

The work logs of an employee shouldn't overlap. The timer and the timesheet refuse a work log that overlaps another one, and say
which one it overlaps. The work log dialog only warns, under the times, so a manager can fix the times of several work logs one by
one. In the *Work Log* settings:

- *Overlapping Work Logs* set to *Everywhere* makes them an error in the dialog and in the services too.
- *Tolerated Overlap Minutes* allows a few minutes of overlap, e.g. for a short call in the middle of other work.

### Billable Work

A work log is billable or not. A new one is billable when its project is: mark internal projects as not billable. Work logs that
aren't billable are left out when you assign work logs to an invoice.

## Projects and Prices

The **Setup** page, in the menu and as a button on the work logs page, has the employees, customers, projects, prices and currencies as
tabs. Managers see all of them, and employees only the projects; the pricing tab also needs `WorkLog:Pricing`. An employee is linked to a
user, and you can only log time for yourself when there is an employee record for your user.

Employees can add projects, so they don't have to wait for a manager. An employee can change the customer of a project only when they
added it and it has no work logs yet; managers can change it until the project has work logs on an invoice, as those belong to that
customer. The project dialog shows the customer read-only when you can't change it.

The tab is in the address, e.g. `WorkLog/Setup/projects`, and an open record after it, e.g. `WorkLog/Setup/projects#edit/3`, so a link
opens the same record. The old addresses of these lists, e.g. `WorkLog/Project#edit/3`, take you to their tab.

The hourly price of a work log comes from the first one of these that has a value; the **Pricing** tab shows the same list above its
records:

1. the price of the employee for the project,
2. the price of the employee for the customer, without a project,
3. the hourly rate of the project,
4. the hourly rate of the customer,
5. the hourly rate of the employee, on the **Employees** tab,
6. the **Default Hourly Rate** of the Work Log settings, else 0.

![The order of the rates above the records of the Pricing tab](../../release-notes/img/unreleased/worklog-pricing-order.png)

An empty rate is skipped, while 0 is a rate, e.g. for a customer whose work is free, such as your own internal work. A price and an
employee's rate are in their own currency, the others in the currency of the project; an employee's rate without one too.

The price is copied to the work log. When you change a rate later, the old work logs keep theirs. To use the new rates for them, check
them and click the recalculate button in the toolbar.

## Invoices

Check the work logs of a customer, and assign them to an invoice with the button in the toolbar. The invoice shows its work logs in its
own dialog. An invoice can only have the work logs of one customer.

A new invoice is a draft. Click **Issue** in its dialog once it is sent: its work logs are then locked, so nobody can change or
delete them, or move them to another invoice, until the invoice is reopened. **Reopen** needs its own permission. The work logs of
an issued invoice show a badge in the timesheet and the entries, and their prices aren't recalculated.

**Issue** saves your changes to the invoice first. It refuses an invoice with a running work log, which couldn't be stopped once it is
locked, or one that isn't billable. Assigning work logs to an invoice leaves out the running ones and the ones that aren't billable,
and a work log on an invoice can't be made non-billable.

### The Invoicing Page

Managers have an **Invoicing** page in the *Work Log* menu for the work that isn't invoiced yet. It opens with the billable work logs of
everybody for this month that aren't on an invoice, oldest first, so a copy or an Excel export lists them in order. The cards at the top
are the customers with such work, with their hours and amounts (when you have `WorkLog:Pricing`). Click a card to filter the list to
that customer, and again, or **All customers**, to clear it.

![The invoicing page, with a card for each customer and the work logs of the chosen one](../../release-notes/img/unreleased/worklog-invoicing.png)

**Assign to Invoice** needs a customer, as an invoice has the work of one customer, and `WorkLog:Pricing` as well as the management
permission. After you pick another customer, the buttons wait until its work logs are listed, and the work logs you checked for the
customer before are unchecked. Your application can add its own buttons to this
page, e.g. to copy the lines to an e-invoice system; they also wait for a customer, and get the customer and the work logs you
checked, or all that are listed when none is, in their order, as Assign to Invoice takes them:

```ts
import type { WorkLogInvoicingAction } from "@serenity-is/pro.apps";

const actions: WorkLogInvoicingAction[] =
    (globalThis as any)[Symbol.for("Serenity.Pro.WorkLog.InvoicingActions")] ??= [];

actions.push({
    action: "copy-e-invoice",
    title: "Copy e-invoice lines",
    icon: "fa fa-copy",
    onClick: context => navigator.clipboard.writeText(context.workLogs
        .map(x => `${x.ProjectName}\t${x.Description}\t${x.Price}`).join("\n"))
});
```

Put this in a script of your application that runs before the page, e.g. the script of the site layout. Import only the types
from `@serenity-is/pro.apps`: the pages of the package come with their own copy of its scripts, so a script that imports
`WorkLogInvoicingGrid` would add the button to another copy of it. `WorkLogInvoicingGrid.actions` is this global list.

### Printing and Sending an Invoice

**Print** opens the invoice as a page to print, and **Download PDF** saves it as a PDF. The invoice has your company at the top, the
customer's billing address, a line for each work log with its date, project, task, description, employee, hours, rate and amount, and
the total due. When the invoice has an amount of its own, e.g. after a discount, that is the total and the difference shows as an
adjustment. A draft prints with a *Draft* mark, so you can check it before you issue it.

Fill in your company in the *Invoice Company Name*, *Invoice Company Address*, *Payment Terms (Days)* and *Invoice Footer* settings,
and the *Billing Address* of each customer.

**Send** emails an issued invoice as a PDF. It goes to the *Billing Email* addresses of the customer, separated by commas, or to the
email of the customer's user when there are none, and you choose which of them get it. The emails are queued with the purpose
`WorkLogInvoice`, and the email queue page lists them with the invoice.

![A printed invoice](../../release-notes/img/unreleased/worklog-invoice-print.png)

To change the invoice, add a view at `Areas/Serenity.Pro.Apps/WorkLog/WorkLogInvoiceReport.cshtml` to your project, e.g. to add your
logo; its model is a `WorkLogInvoiceData`. The email is `Areas/Serenity.Pro.Apps/WorkLog/WorkLogInvoiceEmail.cshtml`, with a
`WorkLogInvoiceEmailModel`. The invoice is the `WorkLog.Invoice` report, which isn't listed on the reports page.

## Customers

Your customers can see their own work in the application. Link a user to a customer with the *User* field of the customer, and give
that user `WorkLog:Customer`:

- The **Invoices** page lists the issued invoices of that customer. Draft invoices stay internal until they are issued.
- An invoice opens read-only, with its work logs, and they can print it or download its PDF.
- The **Work Logs** page lists the work logs of those invoices, read-only. Turn on *Customers See Work Logs Not Yet Invoiced* in the
  settings to show them the rest of the work on their projects too; a work log on a draft invoice then shows no invoice.
- The prices, hours and amounts need `WorkLog:CustomerPrices` as well. The hourly rates of the pricing setup stay hidden.
- Who did the work, the employee of each work log, needs `WorkLog:CustomerEmployees`, also on the invoice they print. An invoice
  you email shows the employees only if the user of the customer has that permission, so a customer never gets them by email
  without it.

Don't give customer users `WorkLog:Lookups`, as it lists the names of all the customers, projects and employees. The customer pages
don't need it.

The pickers of the module read their services, not lookup scripts, so each list applies the rights of the user: a customer user's
invoice filter offers only their own issued invoices, and the tasks picker offers an employee only the tasks of their own work logs.

![An issued invoice as a customer user sees it, with its work logs](../../release-notes/img/unreleased/worklog-customer-invoice.png)

## Reports

The **Reports** page, in the menu and as a button on the work logs page, has four reports. They run on the page and export to Excel,
CSV and PDF, and you can schedule them to arrive by email:

| Report | What it shows | Who sees it |
| --- | --- | --- |
| Hours by Project | The hours of each project in a period, its billable share, and its amount. | Employees and managers |
| Hours by Employee | The hours, days and billable share of each employee. | Managers |
| Billable Share by Month | The hours and billable share of each month, and how much of the billable work is invoiced. | Employees and managers |
| Not Invoiced Yet | The billable work of each customer that is on no invoice, oldest first. | `WorkLog:Pricing` |

An employee only sees their own work logs in these reports. The amounts and the invoiced hours are only shown to users with
`WorkLog:Pricing`, and amounts in different currencies aren't added up. Running timers aren't counted.

The months and the days of the reports start and end in the **business time zone** of the settings, so a report says the same for
everyone, wherever they are. The timesheet keeps the days of your own browser.

The reports are [structured reports](../../services/reporting.md#structured-reports) under the `WorkLog` category, with the groups
`WorkLog/Time` and `WorkLog/Billing`. To add your own, put it in one of these categories.

## Settings

The *Work Log* group of the Settings page has:

| Setting | Default | What it does |
| --- | --- | --- |
| Rounding Minutes | 5 | The step of the timer, when the project and its customer have none. |
| Overlapping Work Logs | Timesheet | Where an overlap is an error: in the timer and the timesheet, or everywhere. |
| Tolerated Overlap Minutes | 0 | The minutes of overlap that are allowed. |
| First Day of the Week | Monday | The first day of the timesheet. |
| Customers See Work Logs Not Yet Invoiced | Off | Whether customer users also see the work logs that are on no issued invoice yet. |
| Default Hourly Rate | Empty | The rate when no pricing, project, customer or employee has one; empty is 0. See [Projects and Prices](#projects-and-prices). |
| Business Time Zone | The server's | Where the months and days of the reports start and end, e.g. `Europe/Istanbul`. |
| Invoice Company Name | Empty | Your company, at the top of a printed invoice. |
| Invoice Company Address | Empty | Its address and contact details, under the name. |
| Payment Terms (Days) | 30 | The days from the date of an invoice to its due date; 0 prints no due date. |
| Invoice Footer | Empty | The text at the bottom of a printed invoice, e.g. how to pay it and your bank details. |

## Permissions

| Permission | What it gives |
| --- | --- |
| `WorkLog:Employee` | Logging time, and editing projects. Employees only see their own work logs. |
| `WorkLog:Management` | The work logs of everybody, changing the customers, employees, prices and invoices, and sending the invoices. |
| `WorkLog:Pricing` | Seeing the prices, amounts and invoices. |
| `WorkLog:Lookups` | Reading the lists of the projects, customers, employees and currencies, e.g. in the pickers of the forms. Not for customer users. |
| `WorkLog:Customer` | For a user linked to a customer: the customer's issued invoices and their work logs, read-only. |
| `WorkLog:CustomerPrices` | For a customer user: the prices, hours and amounts of their own work logs and invoices. |
| `WorkLog:CustomerEmployees` | For a customer user: who did the work, on their own work logs and invoices. |
| `WorkLog:ReopenInvoice` | Reopening an issued invoice, so its work logs can be changed again. |

## Sample Data

The public demo adds sample customers, projects, work logs of the last weeks and two invoices, one issued and one draft. They are in
the `sample:WorkLog` migration tag, so your application only gets them when you ask for that tag. Their dates move forward by full
weeks on start, so this week always has some.

## Removing the Module

The module is in the `Serenity.Pro.Apps` package, together with the [Meeting module](meeting-module.md). To only use the other one, turn the
work log off in `appsettings.json`:

```json
"FeatureToggles": {
  "WorkLog": false
}
```

Its pages, services and permissions are then not available, and its tables are not created in a new database. If you need neither of them, remove
the package reference from the project file of your application. Existing tables and their data are not deleted in either case.

Its tables, whose names start with `wlog_`, use the `ProWorkLog` connection key, which is the same database as the other
StartSharp modules by default.

## See Also

- [Meeting Module](meeting-module.md)
- [Organization & Contacts Module](organization-contacts-module.md)
