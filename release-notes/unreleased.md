# Unreleased

## A New Exception Log (StartSharp)

StartSharp no longer uses StackExchange.Exceptional to log errors. Exceptional stored one row per error, with no way to tell how often the same error happens, to whom, since which release, or whether someone is already looking at it. The new exception log of Pro.Extensions groups the errors into *issues*, keeps the database small, and has a page of its own in the Administration menu.

### Issues and Events

An *issue* is one kind of error of an application: the exceptions with the same type that come from the same method, which is the first frame of the stack trace in the application's own code, e.g. `StartSharp.Northwind.OrderSaveHandler.SetInternalFields`. Each issue has:

- a status: *unresolved*, *resolved* or *ignored*. A resolved issue that fails again becomes unresolved and is marked *regressed*;
- the times and releases it was first and last seen, and how many times it happened;
- hourly counters, for its charts and for the breakdowns by environment, release and machine;
- its latest events (20 by default), each with the message, the user, the request (method, address, query, form, headers and cookies), the browser and the server.

The exception log page lists the issues of the last 24 hours, 7 days or 14 days with a daily chart for each, the key figures above them (unresolved issues, events and users of the last 24 hours, resolved issues of the week), a search, and filters by status, exception type, environment and, when several applications share the database, application. Issues can be resolved, ignored and deleted one by one or together, and the *Live* switch refreshes the list as new errors come in.

![The exception log page with the issues of the last 14 days](img/unreleased/exception-log-list.png)

The page of an issue shows its charts and breakdowns, and its events one by one. The stack trace is folded to the application's own frames, with the library frames between them collapsed, and can also be shown in full or as plain text.

![The page of an issue with its chart, breakdowns and latest event](img/unreleased/exception-log-issue.png)

### Keeping the Database Small

The exception log does not store the same thing many times:

- The stack trace is stored once per issue.
- Only the latest events of an issue are kept, while all of them are counted (`MaxEventsPerIssue`, 20).
- Repeats of the same error for the same user and address within a minute become one event with a count (`RollupSeconds`, 60).
- Events and counters older than 90 days are removed every 6 hours (`RetentionDays`). Issues that a person ignored or gave a detail level stay, as they are rules.

The values of the form fields, query strings, headers and cookies whose names match `MaskPattern`, e.g. passwords, tokens and the authentication cookie, are replaced with `[Filtered]` before an event leaves the request. Exceptions of requests that the client aborted are not logged.

Errors are not written to the database while the request waits. They go into an in-memory queue that a background writer stores in batches, and that keeps them, up to `QueueLimit` (1000), while the database is not available. The page says when events are waiting and why.

### Detail Levels and Rules

Some errors happen all the time and are not worth their space, e.g. an expired antiforgery cookie. How much of an error is stored is its *detail level*:

| Level | Stored |
|---|---|
| `Full` | the latest events with their request details |
| `Light` | the latest events without their request details |
| `CountOnly` | only the counters, so the charts and totals stay right |
| `Discard` | nothing, not even counted |

*Rules* give a detail level to the errors that match all their conditions, and can also ignore their issues: a new issue starts as ignored, and a resolved one that comes back stays ignored instead of becoming unresolved. A rule has one or more of these conditions:

- the exception type, as a full or short name, where `*` matches any text, e.g. `TaskCanceledException` or `*.BadHttpRequestException`;
- a text that the message contains, ignoring case;
- the path of the request, where `*` matches any text, e.g. `/Services/Northwind/Order/*`;
- the HTTP status code.

Rules can be added on the page, on the *Rules* view or from an issue (*Add rule for similar…*). The dialog tells how many of the stored issues a rule matches while it is edited, and can ignore the unresolved ones among them right away. The page shows how many errors each rule matched and when it last did. Removing a rule brings back the issues that it ignored.

![The rules of the exception log page](img/unreleased/exception-log-rules.png)

![The dialog of a rule](img/unreleased/exception-log-rule-dialog.png)

Rules can also come from the settings, where they apply to every installation of the application:

```json
"ExceptionLog": {
  "Rules": [
    { "Type": "TaskCanceledException", "Url": "/Services/*/TrackingStatus", "DetailLevel": "CountOnly", "IgnoreIssues": true },
    { "Message": "The client reset the request stream", "DetailLevel": "Discard" }
  ]
}
```

The built-in rules only count antiforgery and bad request errors (`UseDefaultRules`). A choice made for an issue on the page (*Ignore…* with *Keep from new events*) comes first, then the rules of the page, then the rules of the settings.

### Error References

Each logged error has a *reference*, a key of 32 characters that is not sequential, so it can be shown to a user without telling how many errors there were. The error page of StartSharp shows it, and users who can see the exception log get a link to the error there. `ExceptionLogWriter.GetEventKey(exception)` returns the reference of a logged exception, and `Administration/ExceptionLog#event/<reference>` opens it.

### The Plain Page

When the layout or the scripts of the application are what fails, the page itself may not work. `Administration/ExceptionLog/Plain` shows the exception log as a plain, read-only HTML page without the layout, scripts and styles of the application. When the database is not available, it shows the error of the store and the events that wait in memory.

### Settings

The exception log is configured in the `ExceptionLog` section of `appsettings.json`. All the settings are optional:

| Setting | Default | |
|---|---|---|
| `ConnectionKey` | `ProExceptionLog` | The connection of the tables. Without a `ProExceptionLog` connection, the `ProExtensions`, `ProFeatures` and `Default` ones are tried in that order. |
| `ApplicationName` | the name of the application | Stored with each issue, for when several applications share the database. |
| `Environment` | the environment of the host | e.g. `Production` or `Staging`. |
| `Release` | the version of the application | The informational version of the entry assembly. |
| `ShowAllApplications` | `false` | Lists the issues of all the applications that share the database, with a filter for them. |
| `MaxEventsPerIssue` | `20` | The events kept for each issue. |
| `RollupSeconds` | `60` | Repeats within this time become one event. `0` turns it off. |
| `RetentionDays` | `90` | Events and counters older than this are removed. |
| `QueueLimit` | `1000` | The events that can wait in memory. |
| `InAppPrefixes` | the root namespace | The namespaces of the application's own code, e.g. `StartSharp.`. |
| `MaskPattern` | passwords, tokens, cookies, … | A regular expression for the names of the values that are not stored. |
| `IgnoreAbortedRequests` | `true` | Drops the exceptions of requests that the client aborted. |
| `UseDefaultRules` | `true` | The built-in rules for antiforgery and bad request errors. |
| `Rules` | none | See above. |

The tables are `exc_Issues`, `exc_Events`, `exc_Counters` and `exc_Rules`, which the migrations of Pro.Extensions create in the database of the connection. The prefix keeps them apart from the tables of the application.

### Upgrading

An application that has not applied the template changes keeps working as before: `AddExceptionLogger(connectionString)`, `ExceptionLog` and `SqlErrorStore` are obsolete but still log to the `Exceptions` table with Exceptional. They, and the StackExchange.Exceptional package, will be removed in a later version.

To switch to the new exception log:

1. In `Startup.cs`, call `AddExceptionLogger` without a connection. `app.UseExceptionLogger()` stays as it is.

   ```cs
   // before
   services.AddExceptionLogger(Configuration.GetDataConnectionString(DefaultConnectionAttribute.Key));
   // after
   services.AddExceptionLogger();
   ```

2. Delete `Modules/Administration/User/ExceptionLogPage.cs`, and add the page, its script and its endpoint under `Modules/Administration/ExceptionLog`:

   ```cs
   [PageAuthorize(PermissionKeys.ExceptionLog)]
   public class ExceptionLogPage : Controller
   {
       [Route("Administration/ExceptionLog")]
       public ActionResult Index([FromServices] IOptions<ExceptionLogOptions> options)
       {
           return this.PanelPage(ESM.ExceptionLogPage, ExceptionLogPageTexts.Title, new
           {
               showAllApplications = options?.Value?.ShowAllApplications ?? false,
               plainUrl = "~/Administration/ExceptionLog/Plain"
           });
       }

       [Route("Administration/ExceptionLog/Plain")]
       public ActionResult Plain([FromServices] ExceptionLogPlainPage plainPage, long? issue = null, int? @event = null,
           string? key = null)
       {
           var pageUrl = Url.Content("~/Administration/ExceptionLog/Plain");
           var normalUrl = Url.Content("~/Administration/ExceptionLog");
           Response.Headers.CacheControl = "no-store";
           return Content(issue == null && string.IsNullOrEmpty(key) ? plainPage.RenderList(pageUrl, normalUrl) :
               plainPage.RenderIssue(issue ?? 0, @event, pageUrl, normalUrl, key), "text/html; charset=utf-8");
       }
   }
   ```

   ```ts
   // ExceptionLogPage.ts
   import { panelPageInit } from "@serenity-is/corelib";
   import { ExceptionLogPage } from "@serenity-is/pro.extensions";
   import "@serenity-is/pro.extensions/pages/exception-log.css";

   export default (options?: any) => panelPageInit(ExceptionLogPage, options);
   ```

   The endpoint (`ExceptionLogEndpoint.cs`, route `Services/Administration/ExceptionLog/[action]`, authorized with `PermissionKeys.ExceptionLog`) has the `List`, `Retrieve`, `Update`, `Delete`, `SaveRule` and `DeleteRule` actions, which call the same methods of `IExceptionLogHandler`, passing `User.Identity?.Name` to `Update` and `SaveRule`.

3. In `AdministrationNavigation.cs`, drop `Target = "_blank"` from the *Exception Log* link, as the page is part of the application now. The template also changes its icon to `fa-bug`.

4. Delete the `DefaultDB_20161029_1300_ExceptionLog` migration, which created the `Exceptions` table. The new log does not read that table, which can be dropped once its errors are no longer needed.

5. Optionally, show the reference of the error on `Views/Shared/Error.cshtml`:

   ```cshtml
   @inject Serenity.Abstractions.IPermissionService Permissions
   @{
       var errorReference = ExceptionLogWriter.GetEventKey(
           Context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error);
   }

   @if (errorReference != null)
   {
       <p>Reference: <code>@errorReference</code></p>
   }
   @if (Permissions.HasPermission(StartSharp.Administration.PermissionKeys.ExceptionLog))
   {
       <p><a href="~/Administration/ExceptionLog@(errorReference == null ? "" : "#event/" + errorReference)">Open the exception log</a> to see what went wrong.</p>
   }
   ```

## Switches

`BooleanEditor` has a `switch` option, which shows a switch instead of a checkbox for the same value:

```cs
[BooleanEditor(Switch = true)]
public bool? IsActive { get; set; }
```

Switches, including Bootstrap's `form-switch`, are a little larger than before (2.25em by 1.25em instead of 2em by 1em), so they no longer look thin next to text and buttons, and they show a pointer cursor. Their size comes from the optional `--s-switch-width` and `--s-switch-height` tokens, which the new `switch.css` of Serenity.Extensions reads for both the Serene and the StartSharp themes.
