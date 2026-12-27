# Exception Log

StartSharp logs the errors of your application to its database, and groups them into *issues*. An issue is one kind of
error, so you see how often it happens, to which users and since which release, instead of a list with thousands of
similar rows. Administrators see and handle the issues on the Exception Log page (Administration / Exception Log).

![The exception log page with the issues of the last 14 days](../../release-notes/img/10.9.0/exception-log-list.png)

## Turning It On

The StartSharp template has it on already. These are the two lines in `Startup.cs`:

```cs
public void ConfigureServices(IServiceCollection services)
{
    //...
    services.AddExceptionLogger();
}

public void Configure(IApplicationBuilder app)
{
    //...
    app.UseExceptionLogger();
}
```

- `AddExceptionLogger()` registers the services of the log, and the two [background jobs](background-task-system.md) that
  remove the old entries and send the notifications.
- `UseExceptionLogger()` logs the unhandled exceptions of requests, and sends the exceptions that are logged through
  `ILogger` to the log.

The migrations of Pro.Extensions create the `exc_Issues`, `exc_Events`, `exc_Counters` and `exc_Rules` tables. They use the
`ProExceptionLog` connection, or the `ProExtensions`, `ProFeatures` or `Default` one when there is none. To keep the log
in another database, e.g. one that all of your applications share, define a connection named `ProExceptionLog`.

> The log replaced StackExchange.Exceptional in version 10.9.0. `AddExceptionLogger(connectionString)` with a connection
> string is the old one, which still works but is obsolete. To move to the new log, see the
> [10.9.0 release notes](../../release-notes/10.9.0.md#new-exception-log-startsharp).

## Logging an Exception

You don't need any special code for unhandled exceptions, or for the ones that services return to the browser. When you
catch an exception yourself, log it with `ILogger`:

```cs
try
{
    shipping.UpdateStatus(orderId);
}
catch (Exception ex)
{
    ex.Data["log:OrderId"] = orderId;
    logger.LogError(ex, "The shipping status of the order {OrderId} could not be updated", orderId);
}
```

- The log level becomes the level of the issue: `LogCritical` is *fatal*, `LogError` is *error*, `LogWarning` is *warning*
  and `LogInformation` is *info*. A `ValidationError` is never more than a warning, as it is the mistake of a user.
- The log message, and the `Data` values of the exception whose keys start with `log:`, are shown with the event as *Log
  data*.
- A log message without an exception is not stored. To store one, pass `InformationalException.EventId` as the event ID, e.g.
  `logger.LogInformation(InformationalException.EventId, "The import was skipped")`.
- An exception is logged once for a request, even if several places log it. The same exception object in another request, e.g. of
  a `Lazy<T>` that failed, is logged again. One that implements `INotLoggedException` and returns `true`
  from `NotLoggedException` is not logged at all.

Logging never waits for the database. The events go to a queue in memory, and a background task writes them. When the
database is not available they wait in the queue, and are written when it is back. An event that the database refuses while it
takes others is dropped after three tries, with an error in the normal log of your application.

## Issues and Events

Two exceptions belong to the same issue when they have the same type and come from the same method of your own code, e.g. a
`SqlException` from `OrderSaveHandler.AfterSave`. The message is not compared, as it often has values in it.

The log finds your own code by the name of the application: for `MyApp.Web` it is the types whose names start with
`MyApp.`. If your code has other namespaces too, set `InAppPrefixes`.

| Status | What it means |
| --- | --- |
| Unresolved | Nobody has handled the issue yet. |
| Resolved | Somebody marked it as fixed. If it happens again it becomes unresolved, with a *Regressed* mark. |
| Ignored | It is not in the unresolved list, but it is still counted. |

An *event* is one occurrence of the issue. To keep the database small, the stack trace is stored once for the issue, and
only its latest 20 events are stored. Repeats within a minute, with the same user, request path and server, are stored as one
event with a count. The total number of events and the charts are still right, as every event is counted.

The number of users comes from the stored events, so it can be lower than the real one for a busy issue.

## The Page

The page shows the issues with an event in the last 24 hours, 7 days or 14 days.

- **Search and filters.** You can search by the type, message, method, address or number of an issue, and filter by status,
  exception type and environment.
- **Several issues.** Select issues with their checkboxes to resolve, ignore or delete them together.
- **Live** refreshes the page every 10 seconds.

Click an issue to open its page:

![The page of an issue with its chart, breakdowns and latest event](../../release-notes/img/10.9.0/exception-log-issue.png)

- It shows when and in which releases the issue was first and last seen, its chart, and its environments, releases, servers
  and most affected users.
- *Older* and *Newer* go through the stored events. Each has the request with its form values, headers and cookies, the user
  and the server.
- The stack trace shows your own methods, and folds the ones of the libraries. *Full* and *Raw* show all of it.

### Ignoring an Issue

*Ignore…* has two choices:

- **How long:** forever, for 24 hours or 7 days, or until 100 or 1,000 more events. The issue becomes unresolved again if it
  still happens after that.
- **What to keep** from the new events of this issue, see the detail levels below.

The *Rules* view lists the issues with such a choice, and you can change or remove it there.

### Who Can See It

The page and its services need the `Administration:ExceptionLog` permission. The log can have personal data, e.g. form
values and addresses, so grant it only to the people who work on the errors.

## Detail Levels and Rules

Some errors happen all the time and are not worth their space, e.g. the ones of an expired antiforgery token. A *rule* tells
how much to store from the errors that match it:

| Level | What is stored |
| --- | --- |
| `Full` | The latest events with their request details. This is the default. |
| `Light` | The latest events without the request details. |
| `CountOnly` | Only the counts, for the charts and the totals. |
| `Discard` | Nothing, the events are not even counted. |

A rule can also ignore the issues it matches: the new ones start as ignored, and the resolved ones that come back become
ignored instead of unresolved.

### Rules on the Page

Switch to the *Rules* view and click *Add rule*, or use *Add rule for similar…* in the menu of an issue, which fills in the
conditions from it.

![The dialog of a rule](../../release-notes/img/10.9.0/exception-log-rule-dialog.png)

An error must match all the conditions you fill in. The dialog shows how many of the stored issues match, and can ignore
them now too. When you remove a rule, the issues it ignored become unresolved again.

### Rules in the Settings

Rules can also come from `appsettings.json`, so every installation of your application has them:

```json
"ExceptionLog": {
  "Rules": [
    { "Type": "TaskCanceledException", "Url": "/Services/Northwind/Order/*", "DetailLevel": "CountOnly" },
    { "Message": "was deadlocked", "DetailLevel": "Light" },
    { "StatusCode": 404, "DetailLevel": "Discard" }
  ]
}
```

| Property | What it is |
| --- | --- |
| `Type` | The full or short name of the exception type. `*` matches any text. |
| `Message` | A text in the message. |
| `Url` | The path of the request. `*` matches any text. |
| `StatusCode` | The HTTP status code. |
| `DetailLevel` | One of the levels above. |
| `IgnoreIssues` | Whether the issues are ignored, `false` by default. |

The first rule that matches applies. Two built-in rules come after yours, and only count the antiforgery and bad request
errors; set `UseDefaultRules` to `false` to remove them.

### Which One Applies

The choice you make for an issue comes first, then the rules of the page, then the rules of the settings. There is one
exception: an error that a rule of the settings discards is dropped before the others are checked.

## Passwords and Other Secrets

The values of the form fields, query string parameters, headers and cookies with names like `Password`, `Token`, `Secret` or
`ApiKey` are replaced before an event is stored, and the page shows them as *Filtered*. The sign-in, session and antiforgery
cookies of your application are never stored, whatever their names are. The one-time `code` that an external sign-in sends back
with a `state` is replaced too.

Add the names of your own secrets with `MaskPattern`, a regular expression that ignores case:

```json
"ExceptionLog": {
  "MaskPattern": "iban|^tax"
}
```

Your pattern is added to the default one. To replace the default, also set `UseDefaultMask` to `false`.

The pattern only checks names. A secret that your code writes into the message of an exception is stored, so don't put one
there.

## Error References

Each logged error has a *reference*, a key of 32 characters. The error page of StartSharp (`Views/Shared/Error.cshtml`) shows
it, so a user can send it to you. For users with the permission, the page has a link that opens the error in the log.

To show the reference somewhere else, get it from the exception after it is logged:

```cs
logger.LogError(ex, "The order could not be sent");
var reference = ExceptionLogWriter.GetEventKey(ex);
```

It is `null` when the exception was not logged, e.g. because a rule of the settings discards it.

Open `~/Administration/ExceptionLog#event/<reference>` to see the error. If that event is not stored anymore, the page shows
its issue.

## When the Application Itself Fails

`~/Administration/ExceptionLog/Plain` shows the log as a simple, read-only page that doesn't use the layout, the scripts or
the styles of your application. Open it when an error in one of them breaks the other pages. While the database of the log
is not available, it also shows the events that wait in memory.

It needs the same permission, so it can't help when the sign-in itself doesn't work.

## Notifications

The log can send an email when an error happens for the first time, or comes back after it was marked as resolved. Turn it on
in the *Exception Log Notifications* group of the [Settings page](../../framework/configuration.md#settings-in-the-database),
or in `appsettings.json`:

```json
"DbSettings": {
  "ExceptionLogNotifications": {
    "Enabled": true,
    "Recipients": "admin@example.com, support@example.com"
  }
}
```

| Setting | Default | What it is |
| --- | --- | --- |
| `Enabled` | `false` | Whether the emails are sent. |
| `Recipients` | | Email addresses, separated by commas, semicolons or new lines. |
| `MinLevel` | `Error` | The lowest level to send emails about: `Info`, `Warning`, `Error` or `Fatal`. |
| `NotifyNew` | `true` | Sends the issues that happen for the first time. |
| `NotifyRegressed` | `true` | Sends the resolved issues that happen again. |
| `MaxIssuesPerEmail` | `20` | The most issues in one email. The email tells how many more there are. |

A background job checks every 5 minutes and sends one email for all the issues it finds, so the
[background jobs](background-task-system.md#turning-them-on) have to be on. The links in the email need
`EnvironmentSettings:SiteExternalUrl`. There are no emails about ignored issues, or about
the issues of other applications, so turn them on in each application that needs them.

If an email can't be sent, or an error reaches the database late, a later email has it, for up to 3 days. If you have your own
`IExceptionStore`, implement `KeepsNotified`, `SetNotified` and `ListIssuesToNotify` for this. Otherwise an email only has the errors since the last run
of the job.

## Several Applications

Applications can share a log database. Each issue belongs to the application it comes from, and the page of an application
shows only its own issues. Set `ShowAllApplications` to `true` in one of them to see all the issues there, with a filter for
the application.

## Settings

All the settings are optional, and are in the `ExceptionLog` section of `appsettings.json`:

| Setting | Default | What it is |
| --- | --- | --- |
| `ConnectionKey` | `ProExceptionLog` | The connection of the log database. |
| `ApplicationName` | The name of the host application | What the issues of this application are stored under. |
| `Environment` | The host environment, e.g. `Production` | Shown with the events, and can be filtered on the page. |
| `Release` | The version of the application | Shown as the first and last release of an issue. |
| `ShowAllApplications` | `false` | Shows the issues of the other applications in the database too. |
| `MaxEventsPerIssue` | `20` | The number of the latest events stored for an issue. |
| `RollupSeconds` | `60` | Repeats within this time are stored as one event with a count. `0` turns it off. |
| `RetentionDays` | `90` | The days events, counts and issues without new events are kept. `0` keeps them forever. |
| `MaxListedIssues` | `2000` | The most issues the page reads, starting from the last seen ones. `0` for no limit. |
| `QueueLimit` | `1000` | The most events that can wait in memory. When it is full, the oldest ones are dropped. |
| `InAppPrefixes` | The application name, without `.Web` | The starts of the type names of your own code. |
| `MaskPattern`, `UseDefaultMask` | | See [Passwords and Other Secrets](#passwords-and-other-secrets). |
| `Rules`, `UseDefaultRules` | | See [Rules in the Settings](#rules-in-the-settings). |
| `IgnoreAbortedRequests` | `true` | Drops the cancellation errors of requests that the browser aborted. |
| `PagePath` | `Administration/ExceptionLog` | The path of the page, for the links in the notification emails. |

If you set `ConnectionKey` to another key, the migrations still create the tables in the database of the `ProExceptionLog`
connection. Defining a connection with that name is simpler.

The issues that you ignored, or chose a detail level for, are not removed by `RetentionDays`, so your choice stays.
