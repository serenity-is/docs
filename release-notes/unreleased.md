# Unreleased

## Upgrade Notes

- Excel files now show UTC dates in local time, like your grids do. List exports use the time zone of the user's browser, others the one of
  the server. Set `ExcelExport:TimeZone` to choose another one, or `ExcelExport:ConvertUtcDates` to `false` to keep UTC, see
  [Reporting](../services/reporting.md#data-only-reports-excel--csv).
- If your `appsettings.json` has `UseSsl` in `SmtpSettings`, replace it with `SecureSocket`, as `UseSsl` never did anything. Use `StartTls`
  for port 587 or `SslOnConnect` for port 465. The default, `Auto`, uses encryption if the server offers it.
- The `Body` column of new emails in `mail_Messages` is empty, which saves much space. If your own queries read it, load the message from
  `SerializedMessage` instead (StartSharp).
- If you use the SQL distributed cache with SQL Server or MySQL, a migration creates its table again, so the cached values are lost once
  (StartSharp).
- A scheduled report whose saved parameters are no longer in the report now fails instead of going on without them. The owner sees which ones,
  and can open the report from the schedule, check its parameters and save it again (StartSharp).
- Emails about new errors only have the errors of the application that sends them, also with `ShowAllApplications`. If only one of your
  applications sends them for all, turn them on in the others too, see [Exception Log](../startsharp/features/exception-log.md) (StartSharp).
- CSV files of reports now have the values that your cell decorators set, like the page and Excel do (StartSharp).
- If you set `HeaderHtmlUrl` or `FooterHtmlUrl` to the address of a page and use Puppeteer, set it to the HTML of the template instead. The
  address was printed as text before, and now gives an error (StartSharp).
- If you have your own copy of `TranslationRepository.cs` or `TranslationGrid.tsx`, take over their changes, so that users who save
  translations at the same time don't lose texts.
- If you use the Work Log with PostgreSQL or Oracle and have prices of an employee for both a customer and one of its projects, use
  **Recalculate** for the work logs that aren't invoiced yet, as they may have the price of the customer (StartSharp).
- Invoices of the Work Log round half a cent up, like the lists. An invoice without a typed amount may change by a cent when you print it
  again (StartSharp).
- The **Demo Login** button of the email client is off by default. Set `EmailClient:DemoLogin` to `true` if you want it (StartSharp).
- Links in the Azure and Glassy themes now have the color of the theme instead of the blue of Bootstrap, and gray texts are a bit darker in
  some themes. If you prefer other colors, set the tokens in your site CSS, see
  [Themes](../startsharp/features/premium-themes.md) (StartSharp).
- If you have calculated properties in rows with `[GenerateFields]`, they are no longer fields of the row. Use `fields.Name[this]` in the
  property if you need one, see [Entities](../framework/data-access/entities.md#startsharp-and-row-fields-source-generator) (StartSharp).
- Interfaces of `[GenerateInterface]` now include the public properties and events of the class. Add `[NonInterfaceMember]` to the ones you
  don't want (StartSharp).
- If your build shows an error about `sergen.json`, correct the line it names. The file was ignored before (StartSharp).
- If your `tsbuild.js` sets an `outdir` that isn't named `esm`, old files in it are no longer deleted. Set `clean: true` if only the build
  writes to that folder.
- If you publish your own npm package, its `dts` script may now show errors in your typings that `skipLibCheck` hid.
- Functional tests no longer use the real databases and mail server of your settings files. Add a test database for the connection, or
  override `AllowRealConnection`. Emails are written to `EmailPickupPath`.
- If your code sets `DisplayNames`, `Descriptions`, `Properties` or `Settings` of an `OpenIdApplication` or `OpenIdScope`, use a `Dictionary`
  instead of an `ImmutableDictionary`. The names and descriptions have culture names like `de` as keys (StartSharp).
- `RegisterDataProviders` is now in `Startup.DataProviders.cs`, and in StartSharp the OpenID setup in `Startup.OpenId.cs` and
  the sign-in, users, roles and account features in `Startup.Accounts.cs`. If you changed them in `Startup.cs`, e.g. to use PostgreSQL,
  move your changes to the new files when you upgrade the project.
- In new Serene projects, only a super admin can grant the user, role and permission management. Other administrators can only grant the
  `Administration:` permissions they have, and can't change or delete a user who has more. Change it in `PermissionGrants`, see
  [Authorization](../framework/authorization.md).
- In new Serene projects, users get an email when their password changes, as in StartSharp. Set `AccountEventEmails:Enabled` to `false` if
  you don't want it.

- The columns and forms are now a script of their own, so your users don't download the large `Base` bundle again after each sign-in. If you
  upgrade the project by hand, remove `dynamic://ColumnAndFormBundle` from `appsettings.bundles.json`, and add
  `@Html.Script("dynamic://ColumnAndFormBundle")` after `@Html.ScriptBundle("Base")` in `_LayoutHead.cshtml`.
- If a list handler of yours adds a join that can return the same record more than once in a way that isn't declared in the row, nothing
  changes for it. If the row itself declares such a join, override `ApplyPageByKey` in the handler and leave it empty, see
  [Far Pages of Large Tables](../services/list_request_handler.md#far-pages-of-large-tables).
- Cards with a `ClientGrid` of more than 200 rows now scroll instead of showing all of them. Set `maxFullRows` to change it (StartSharp).

## Features

- Large lists are much faster on far pages and when you sort them. In our test with 1 million orders, the last page takes 0.2 seconds
  instead of 10, and sorting by the customer name 0.8 instead of 4.9. You don't need to change anything, see
  [Far Pages of Large Tables](../services/list_request_handler.md#far-pages-of-large-tables).
- Your users download much less: the first page after sign-in needs less than half as much as before, and after you restart or deploy your
  application, they keep the scripts and styles that didn't change.
- New limits keep your server responsive: up to 4 large Excel files are prepared at once, and a user can save up to 1,000 preferences of 1 MB.
  You can change them in `ExcelExport` and [`UserPreferences`](../grids/persisting_settings.md).
- The ClamAV scan takes files up to 100 MB instead of 25 MB, and no longer waits forever for a server that doesn't answer. See
  `MaxStreamSize` and `TimeoutSeconds` in [Antivirus](../av.md).
- `WhereEqual(row, emitIsNull: true)` finds the records without a value for the fields that you set to `null`. See
  [Query Building Helpers](../framework/data-access/entity-crud.md#query-building-helpers).
- You can translate the buttons of the report dialog and the title of the reports page.
- Your save, delete and undelete behaviors can implement `IRequestEndBehavior` to clean up at the end of each request, also when it fails.
  See [Service Behaviors](../services/behaviors.md#behavior-interfaces).
- Queued emails wait up to 72 hours when your mail server can't be reached, instead of failing after 15 minutes. See
  [How It Sends](../startsharp/features/batch-mail-queue.md#how-it-sends) (StartSharp).
- Many reports scheduled for the same time no longer start all at once: up to 10 run together. You can change it with
  `MaxRunsAtOncePerJob`, see [Several Servers](../startsharp/features/background-task-system.md#several-servers) (StartSharp).
- Saving a translation takes much less time, as only the saved texts are loaded again (StartSharp).
- The link in the email of a scheduled report opens it with the same parameters, for the same days. See
  [Scheduled Reports](../startsharp/features/background-pdf-reports.md) (StartSharp).
- Line charts of reports show all their series (StartSharp).
- You can limit the mail servers that your users connect to in the email client with `AllowedHosts`. See
  [Settings](../startsharp/features/email-client.md#settings) (StartSharp).
- You can click in the tables and charts of a dashboard with the keyboard: select a row, a link or a value with the arrow keys, and press
  Enter (StartSharp).
- You can set how long the tokens of the OpenID server are valid with `TokenLifetime`, for all applications or only one. See
  [Token Lifetimes](../startsharp/features/openid-integration.md#token-lifetimes) (StartSharp).
- `AddAccountServices()` registers the basic services of the accounts with one call, e.g. the password rules and the confirmation of sensitive
  actions. `AddProAccountServices()` also adds the activity log, the sessions and the my account page of StartSharp. See [Initialization and Startup](../framework/initialization.md).

## Bug Fixes

- `AddAccountRateLimiter()` no longer replaces the `GlobalLimiter` and `OnRejected` that you set before it. Both limits apply now.
- The consent page of the OpenID server shows the translated name of an application from `DisplayNames` in your settings, which was
  ignored before (StartSharp).
- Security: `SingleLineTextFormatter` handles HTML in cell texts safely. Please update soon if you use it for texts that your users enter, or
  the Meeting module (StartSharp).
- Excel files show numbers and dates with formats like `n2`, `p0` or `D` correctly, and have dates before 1900 as text.
- **Yes** in the unsaved changes question of a dialog saves it also when its buttons are in the footer.
- Closing the progress dialog of a bulk action no longer leaves it running. Use **Cancel** to stop it.
- `GetNextNumber` goes on after `C9999` with `C10000` and `C10001`, skips values that aren't numbers, and never suggests a used one. If two
  users may add records at the same time, add a unique index to the field.
- Downloaded reports keep spaces and letters like `ü` in their file names.
- Concurrency version triggers work for several tables with long names, and are dropped from the right schema.
- Security: wkhtmltopdf sends the cookies of a report only to the host of its URL. If a header, footer or additional page on another host
  needs them, add them to `CustomArgs`, see [WKHtmlToPdf](../services/reporting.md#wkhtmltopdf).
- The *Product Excel Import* sample needs much less memory, as it reads only the first sheet of the file (StartSharp). If you copied it to
  your project, take over `ExcelSheetReader.cs` and the changes of the endpoint.
- Date editors show a message for a text that starts with a T, e.g. `Tomorrow`, instead of taking it as empty.
- A service lookup that sorts its items in the browser uses the right field if its name ends with `Desc` or `Asc`, e.g. `ItemDesc`.
- Grid cells no longer show `&` and `<` as `&amp;` and `&lt;` after you edit a cell of the row.
- Dragging rows works as you expect: the row you press is the one that moves, it follows your finger on a tablet, and the drag ends when you
  release the button outside the window. If you handle `onDragEnd` of a grid yourself, only clean up when `cancelled` is set.
- You can scroll to the end of very long lists on scaled displays and zoomed pages.
- The keyboard works better in grids: right to left the grid scrolls with the active cell, Ctrl+Home and Ctrl+End keep the active column, and
  the active row no longer hides behind frozen rows.
- Pinned columns keep their headers when a grid is shown right after its columns are set.
- An editor in a grid inside a row, e.g. in row details, keeps the focus, and closing a grid no longer discards what you type in another one.
- Ctrl+click deselects the only selected row, and large selections are much faster.
- Tooltips that a formatter sets are shown now.
- Grids clean up the elements of a formatter when their row is scrolled out of view. If your formatter keeps an element and returns it again,
  see [Elements in Cells](../grids/formatter_types.md#elements-in-cells).
- If you use jQuery, grids also clean up its events and widgets in the cells they remove, and signals end when jQuery removes their contents.
- The number editors of SleekGrid, `FloatCellEdit` and `IntegerCellEdit`, show a message for a text that isn't a number, instead of taking
  `1,5` as 1. See [Built-in Editors](../grids/cell-editing.md).
- In DomWise you can use a `Show` in a `Show`, and signals at any level of a class list. Sliders get the right value in any order of their
  properties.
- The audit log no longer misses what is saved after a failed record in the same transaction, e.g. in an Excel import that skips bad rows
  (StartSharp).
- The exception log now works with PostgreSQL, MySQL and Firebird, and you can change settings on the Settings page with PostgreSQL
  (StartSharp).
- One error that the database refuses no longer stops the exception log, and emails about new errors no longer miss any when the mail server
  or the database is away for a while. See [Notifications](../startsharp/features/exception-log.md#notifications) if you have your own
  `IExceptionStore` (StartSharp).
- Old account events are no longer imported into the audit log again and again after 90 days. If you upgraded from a version before 10.11.0,
  please update before March 2027 (StartSharp).
- The audit log handles many events better: you can export up to 50,000 of them to CSV, the activity chart counts all of them, and saving an
  order with many lines sends far fewer commands (StartSharp).
- An order line that you move to another order is in the history of both orders (StartSharp).
- The search box of the exception log works after **Clear Filters**, rules only apply to the errors they match, and an error from before you
  resolved an issue no longer opens it again (StartSharp).
- Security: the exception log no longer stores the one-time codes of external sign-ins, and the values of changed settings no longer go to
  the application log (StartSharp).
- A stored setting that no longer fits its type is skipped with a warning, instead of making the other settings of its class fail
  (StartSharp).
- Typing in CKEditor counts as activity for the idle timeout (StartSharp).
- You can queue emails to thousands of recipients. Before, one to more than about 500 was never sent (StartSharp).
- Queued emails are no longer sent twice or stuck in *Sending* when the database or the server stops at the wrong moment (StartSharp).
- One address that the mail server refuses no longer keeps a scheduled report from the others, as each recipient gets an own email
  (StartSharp).
- Security: the email queue page hides more in sensitive emails, and no longer gives their attachments (StartSharp).
- Background jobs work with PostgreSQL (StartSharp).
- The email queue works with Firebird again. A migration repairs its table and keeps your old emails (StartSharp).
- One background job with a mistake no longer stops the others, and jobs run on time and only once with several servers (StartSharp).
- The switch of a schedule changes only the switch, and the schedule dialog tells you when an interval or a time isn't valid (StartSharp).
- When you mention someone in a note, Enter picks the user you typed, also when you type fast (StartSharp).
- The notifications show the next ones after you archive all in the list, and one record that can't be read no longer hides the others
  (StartSharp).
- A link to a record or a report, e.g. in an email, still opens it when the user has to sign in first.
- Users who save translations at the same time no longer lose texts, and what you type during a save is kept.
- The Translations and Languages pages only count the texts that are really translated, not the ones shown in another language
  (StartSharp).
- Scheduled reports use the day in the time zone of their schedule, e.g. for *Last Month*, the number and date formats of their owner, and the
  current email address of the owner (StartSharp).
- Excel files of reports show their totals also in the preview of a phone or an email program (StartSharp).
- Reports show enum values with their titles on the page and in PDF files, and negative values in bar charts correctly (StartSharp).
- The Reports page tells you when something can't be loaded, and **Send now** shows the result when the report is sent (StartSharp).
- **Cancel** in the export dialog stops the export, and the dialog shows the right number of rows for a grouped grid (StartSharp).
- The SQL distributed cache no longer mixes up keys that differ only in case, and cleaning it is much faster (StartSharp).
- The SQL file storage uses half the memory to read a file, and a file no longer looks empty while it is overwritten (StartSharp).
- The SQL file storage works with PostgreSQL, SQLite, Oracle, MySQL and Firebird too, and the SQL distributed cache with PostgreSQL. Before,
  they were only reliable with SQL Server (StartSharp).
- PDF files no longer start any number of browsers when `KeepBrowserOpen` is off, and work again after the server stopped during the
  first download of the browser (StartSharp).
- The Work Log uses the price of the project before the one of the customer also with PostgreSQL and Oracle, its invoicing page works with
  PostgreSQL, and hours and amounts in its lists are exact with Firebird (StartSharp).
- You can always stop a Work Log timer, also when another work log covers its start, and switch tasks as quickly as you like. Saving a dialog
  you opened earlier no longer starts a stopped timer again (StartSharp).
- Assigning many work logs to an invoice and recalculating their prices is two to three times faster (StartSharp).
- Customer users can export their work logs to Excel, and invoices without a currency show the one of their work logs (StartSharp).
- Two employees or customers can no longer get the same user, and an employee has one price for each customer and project (StartSharp).
- Meetings: **Add Meetings to the Series** uses the day and time that the last meetings were moved to. A meeting that you made longer alone keeps
  its length, and a cancelled one changes with the others (StartSharp).
- Meetings: pictures in the minutes are also in the printed minutes and the PDF (StartSharp).
- Meetings: when you move a meeting to another time, the people who replied are asked again whether they come (StartSharp).
- Meetings: you see a warning when you assign an action to a user who can't see the meeting (StartSharp).
- Meetings: **Send Updates** emails the attendees without a user also when that kind of notification is turned off. The settings are for the users
  (StartSharp).
- Meetings: lists are much faster when there are thousands of meetings (StartSharp).
- Email client: attachments can be downloaded again, and pictures in emails show (StartSharp).
- Email client: invitations show their message, a search finds the newest email too, and you can reply to names like "Doe, John". Replies stay
  in the same conversation (StartSharp).
- Email client: it works with mail servers that keep all folders under the inbox, and tells you when the server refuses your password
  (StartSharp).
- Email client: **Delete** and **Move** never use messages of another folder, also when a folder can't be loaded (StartSharp).
- Pivot tables can filter by any number of days, and the records behind a value have all the columns you choose (StartSharp).
- Failed calls of the AI assistant no longer use up the daily tokens of your users (StartSharp).
- Security: the totals and groups of a list use the same field expressions as its rows. Please update soon if you change values with
  `MapFieldExpression` (StartSharp).
- **Asc** and **Desc** in the header menu of a column are no longer swapped, and sorting with it keeps what you type in a cell (StartSharp).
- Inline editing no longer loses changes: you can go on typing while a save runs, saving one row keeps the changes of the others, and a new
  row is saved only once. See [Saving and Undoing](../startsharp/features/grid-edit-controller.md#saving-and-undoing) (StartSharp).
- Infinite and virtual scrolling keep your unsaved cells when more rows load, and no rows are missing or repeated when others change the
  list (StartSharp).
- Grids with summaries load with numeric columns that are `[NotMapped]` or, in SQL Server, come from a subquery. Averages also work with
  Oracle and with `money` columns in PostgreSQL (StartSharp).
- Groups by a date or a translated name show the totals of all their rows, not only the ones of the page. Groups also follow the sort
  direction of their column (StartSharp).
- The query bar uses the days of your time zone for UTC columns, and tells you that it can't read a time after a date (StartSharp).
- The search of a header filter finds `'` and `&`, long lists open much faster, and the list opens at the right place in a scrolled dialog
  (StartSharp).
- **New** and the back button save your changes, or ask, before they leave the form of an `EntityGridDialog` with automatic saving
  (StartSharp).
- Cards show only the rows that the filters leave, and you can use links, buttons and inputs in them with the keyboard (StartSharp).
- **Reset All Settings** and favorite views also remove the summaries you added (StartSharp).
- The `autoSizeAllJustOnce` and `useExplicitWidths` options of `AutoColumnWidthMixin` work (StartSharp).
- Date editors read their own dates in Arabic, Korean, Hungarian, Slovak, Slovenian, Croatian and Bosnian. Before, a record with a date
  could not be saved in these languages. Dates show without spaces there, e.g. `2025.02.22`, and you can type them with spaces too.
- Dates in Arabic and Persian have the right month names in the browser. They had the ones of the Hijri and the Persian calendar.
- A range you pick from the list, e.g. *This Year*, keeps its name also when another range has the same days (StartSharp).
- The date range, color and time zone editors tell you when they can't read a text, instead of saving nothing or a value that is ignored.
  You can type a color without `#` (StartSharp).
- A wizard in a modal asks before it closes, and one without a cancel message can be closed (StartSharp).
- You can use the language, theme and user menus, and the icons of the grouping bar, with the keyboard (StartSharp).
- You can reach the *now* button of the date and time editor with Tab, and press it with Enter.
- The global search waits until it is ready when you type quickly after opening a page, also for Enter (StartSharp).
- The date picker, column headers, tabs and badges are easier to read in several themes, especially in the dark ones (StartSharp).
- The open form of an `EntityGridDialog` is beside the grid, and no longer covers half of it (StartSharp).
- The email queue and audit log pages are mirrored in right to left languages (StartSharp).
- Dashboards: links open yes/no filters as they were, filters that you set quickly all keep their values, and a filter that depends on another
  one is cleared when a click changes that one (StartSharp).
- Dashboards: dates in charts, lists, funnels and numbers follow the language of the user, and chart tooltips show amounts with separators
  (StartSharp).
- Dashboards: a number with the *Last* aggregate is right for more than 1,000 rows, and the trend of a balance no longer falls to zero on
  days without a row (StartSharp).
- Dashboards: two designers who each add a widget can combine their changes, and **Refresh** tries a widget again that couldn't be loaded
  (StartSharp).
- Three order samples no longer delete the lines of an order when you save it, and the trash icon of a Northwind note deletes the note you
  click. Check your project if you copied one of them, see the changelog.
- The discount of a Northwind order line is a ratio on all pages, e.g. `0.15` for 15%, so orders and reports show the same sales.
- The samples got many more fixes: the chart of the orders by month, the invoice, the order wizard, the map editors, the blog and the
  Bootstrap form (StartSharp).
- You see why a row, handler or editor can't be generated: the build names it, and still generates the others. Server types stay as they are
  while you type (StartSharp).
- `[GenerateFields]` rows can have `virtual`, `required` and `private set` properties, and can be nested in another class (StartSharp).
- An editor that you also export with another name no longer removes the attributes of your other editors (StartSharp).
- Builds with compressed scripts are faster, and compressed files are always up to date.
