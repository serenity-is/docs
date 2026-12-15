# Unreleased

These notes cover the changes in Serenity and StartSharp since 10.16.0. For a complete list, see the [Serenity Change Log](https://github.com/serenity-is/Serenity/blob/master/CHANGELOG.md).

## Notifications (StartSharp)

The new bell in the header tells users that a colleague mentioned them in a note, or replied in a conversation they take part in. A click opens the record on its **Notes** tab:

![The notifications panel under the bell of the header, with a mention in a note on an order](img/unreleased/notifications.png)

If a user doesn't read a mention in the application in 10 minutes, they also get an email with a link. It says who mentioned them and on which record, but doesn't have the text of the note. Users choose what they get, and how, in their My Account page:

![The notification settings of the My Account page, with a switch for the application and one for email](img/unreleased/notification-settings.png)

- **Only for users who may see it.** A mentioned user who can't open the record gets nothing, and the author is told under the note, as soon as it is saved, that the user could not be notified. A user that the author can't find with `@` is never notified, even if the request is made by hand with their username. A user who later loses access to the record no longer sees its name, its ID or the note.
- **Your own notifications.** Derive from `NotificationType`, register it with `AddNotificationType`, and publish with `INotificationPublisher`, e.g. in a save handler. The preferences, the emails and the permission check of the record come with it.
- **Other channels.** Implement `INotificationChannel` to also send them another way, e.g. by SMS.

New StartSharp projects have the notifications, and [existing ones can add them](#adding-the-notifications-to-an-existing-project). See [Notifications](../startsharp/features/notifications.md).

## AI Assistant (StartSharp Business)

The new assistant answers questions about the records of the application, e.g. "Who are our top 5 customers by order total?", in a panel beside the page. Open it from the header or with Ctrl+J. It knows the list with its filter, the selected records and the open record, and the records in its answers are links.

- **Only reads.** It can find, count, group and add up records, but can't change anything.
- **As the user.** The records come from the list handlers, so the permissions and the filters of the user apply.
- **Only what you choose.** It reads the rows with `[AIAssistantData]`, and only the properties with `[AIAssistantInclude]`. These are sent to the provider of the model.
- **Your model.** Use Claude, any provider with an OpenAI compatible API, or your own server.
- **Limits.** There are limits for each user and for the site, by minute and by day.

It is off until you choose a model in the settings and give users the **AI Assistant** permission. See [AI Assistant](../startsharp/features/ai-assistant.md).

It is in the new `Serenity.Pro.BusinessExtensions` package, which will have the other features of the Business level that don't need a large library.

## New Meetings Page (StartSharp)

The Meeting module has a new page that lists the upcoming and past meetings by day:

![The meetings page, with the upcoming meetings grouped by day](img/unreleased/meetings.png)

The **Calendar** view shows them by month, week or day. Drag a meeting to move it to another day or time, and double-click a day to add one:

![The meetings in the month view of the calendar, with the colors of their types](img/unreleased/meeting-calendar.png)

A click opens the page of the meeting, where you prepare the agenda, write the minutes, and follow up the actions, without a dialog for each:

![The page of a meeting, with its agenda, minutes, decisions and action items](img/unreleased/meeting-record.png)

- **Private meetings.** Only the people in a private meeting see it, including its notes, files and history. A meeting type can make all its meetings private, or need a permission or a role to see or edit them.
- **Replies.** The attendees reply to the invitation, and you see who is coming. After the meeting, you set who attended.
- **Conflicts.** You get a warning when a person or a room is already in another meeting at that time.
- **Cancel and restore.** A cancelled meeting stays in the list with its reason.
- **Who can edit.** Everybody who sees a meeting can edit it, as before. Choose a permission in the **Settings** page to leave it to the ones who run it.
- **Repeating meetings.** A new meeting can repeat every work day, every week or two, or every month on the same day or weekday. Changes and cancellations go to this meeting or to the following ones too, open actions of earlier meetings show on the later ones, and calendars get one repeating event.
- **Notifications and calendar invitations.** People are told when they are invited, when a meeting moves or is cancelled, and when an action is assigned to them. Users get a notification whose email adds the meeting to their calendar. Attendees without a user get an email invitation, after you choose **Send** when you save.

To try it with sample meetings, see [Sample Meetings](../startsharp/features/meeting-module.md#sample-meetings).

See [Meeting Module](../startsharp/features/meeting-module.md), and [what changes for existing projects](#the-new-meetings-page).

## One Package for Meeting and Work Log (StartSharp)

The Meeting and Work Log modules are now together in the new `Serenity.Pro.Apps` package. Its modules are samples to copy from, but can also be used as they are. `Serenity.Pro.Meeting` and `Serenity.Pro.WorkLog` are no longer published.

The namespaces, tables, permissions and addresses are the same. You can turn a module off in `appsettings.json`:

```json
"FeatureToggles": {
  "WorkLog": false
}
```

See [how to upgrade](#moving-to-serenityproapps).

## Other Improvements

- **Calendar for your own records.** The calendar of the meetings is a component, `EventCalendar`, that you can use for anything with a start and an end. It has month, week, day and agenda views, and moves events by dragging. See [Showing Records in a Calendar](../startsharp/features/page-components.md#showing-records-in-a-calendar) (Pro.Extensions).
- **Icon and permission editors.** Use the new `[IconEditor]` and `[PermissionKeyEditor]` to let users choose an icon, or a permission or role, in your own forms. See [Editors](../editors/readme.md#choosing-an-icon-or-a-permission-startsharp) (Pro.Extensions).
- **Toolbars with the keyboard.** Set the new `tabStops` option of a `Toolbar` to reach its buttons with Tab, and press them with Enter or Space (@serenity-is/corelib).
- **Addon tabs in more dialogs.** The **Notes** and **History** tabs are now also tabs in a dialog that has the tabs in its own template, like the customer dialog of the Northwind sample. They were buttons or menu items there (@serenity-is/corelib).
- **Notes of customers.** The customers of the Northwind sample now have the notes with replies, reactions and mentions, both in their dialog and in the details beside the list. The customer dialog also has a new form with tabs, like the order dialog (StartSharp).
- **Larger notes.** The texts and the icons of the notes and of the side pane of dialogs are a bit larger (Pro.Extensions).
- **Duplicate button.** In dialogs that show **Duplicate**, it is now in the "..." menu, like **Delete**. To keep it in the title bar of a dialog, see [Split Save and Button Placement](../dialogs/entitydialog.md#split-save-and-button-placement) (@serenity-is/corelib).
- **Dialog tabs.** Use `selectDialogTab` to open a tab of a dialog by its key, also when the tab is added after the dialog loads. The `DialogTab` of an [entity link](../framework/entity-links.md#opening-a-link) now works with these too (@serenity-is/extensions).
- **Background requests.** Add `[PassiveRequest]` to a service action that your pages call by themselves, e.g. every minute, and its calls don't keep the user signed in. See [Sessions](../framework/accounts.md#sessions) (Serenity.Extensions).
- **No duplicate emails.** Set the new `Uid` of `EmailSendOptions` when you may have to send an email again without knowing whether it was sent. The email queue doesn't add an email that it already has (Serenity.Extensions, Pro.Extensions).
- **AI connections.** Describe your AI providers once, each with its own key and model, and choose one by name for the assistant and for AI translation. Switching can't send the key of one provider to another. See [AI Connections](../startsharp/features/ai-assistant.md#ai-connections) (Pro.Extensions).
- **Limits for AI translation.** Set how many requests, texts and characters the AI translation can use, for a minute and for a day, to control its cost. They are off by default. See [Limits](../startsharp/features/translations-languages.md#limits) (Pro.Extensions).
- **Settings for one application.** Start an environment variable with the name of your project, e.g. `StartSharp_SmtpSettings__Host`, to set a value only for that application. It also overrides `appsettings.machine.json`. Existing projects need [one line in `Program.cs`](../framework/configuration.md#environment-variables) (StartSharp, Serene).
- **Link and list buttons.** The HTML editor with Tiptap now has buttons for links and for bullet and numbered lists. The link button adds, changes or removes a link. To hide them in an editor of yours, return `link: true` or `listOptions: true` from `getTiptapToolbarHidden` (@serenity-is/corelib).
- **Show HTML of users.** Use the new `sanitizeHtmlToFragment` function to show HTML written by users, e.g. in a formatter or in JSX. Unlike `innerHTML`, inline styles like text alignment also work under a content security policy that blocks them (@serenity-is/corelib).
- **Column widths in dashboard tables.** The tables of dashboards now size their columns from their contents, so a table with a few narrow columns no longer has a scroll bar. Resize a column while you edit the layout, or set its new *Width*, to keep it at a width. The widths that viewers set are kept for them too (Pro.Dashboards).
- **After a commit.** If you only have the connection, use the `Committed` event of its [transaction](../framework/data-access/sql-connections.md#unitofwork-and-iunitofwork) to do something after the commit (Serenity.Net.Services).

## Bug Fixes

- Grids with a few quick filters beside the search no longer leave an empty strip under their last row until the window is resized (Pro.Extensions).
- Emails rendered from a view in the background, e.g. in a job, no longer fail with "Cannot resolve scoped service" (Serenity.Extensions).
- Pinned date range filters of a grid are no longer wider than the grid on phones (Pro.Extensions).
- The averages of whole number fields in the footers and groups of grids now have decimals on SQL Server and Firebird. They were cut to a whole number, e.g. 23 instead of 23.8 (Pro.Extensions).
- A dialog with an HTML editor no longer says "You have unsaved changes." when you close it without an edit. The editor adds a line break or other small changes to the HTML it loads, which looked like an edit. Records saved without editing that field now also keep their HTML as it was (@serenity-is/corelib).
- The HTML editor with Tiptap no longer loses the saved alignment of a text, e.g. in the descriptions of meeting decisions. It happened under a content security policy that blocks inline styles, like the one of StartSharp, which also logged an error in the console for each style (@serenity-is/corelib).
- The HTML editor with Tiptap now saves a text that has only an image or a horizontal line. It was saved as empty (@serenity-is/corelib).
- The HTML editor with Tiptap no longer stays editable in a read-only form. It happened when the form became read-only before Tiptap was loaded (@serenity-is/corelib).
- A click on a link in the HTML editor with Tiptap no longer opens it while you edit. Use the link button to change it (@serenity-is/corelib).
- The buttons of the HTML editor with Tiptap no longer show keys like `Controls.HtmlContentEditor.Bold` in a layout that loads the local texts after corelib (@serenity-is/corelib).
- An HTML editor whose value is set twice in a row, e.g. in `afterLoadEntity`, now shows the last value instead of the first one (@serenity-is/corelib).
- The AI translate buttons in the **Localizations** tab of dialogs translate each text. They repeated the translation of the first text for 3 hours (Pro.Extensions).
- **Reset All Settings** no longer hides all the columns of a dashboard table or a dataset preview (Pro.Dashboards).
- Hovering a button of a switch or a stepper in a toolbar no longer highlights all of them (Serenity.Extensions).
- A date and time editor in UTC, e.g. the end of a meeting, no longer saves a time set from code as if it were UTC, which moved it by the offset of your time zone (@serenity-is/corelib).
- A meeting keeps its unique ID when it is saved. Each save gave it a new one (Pro.Apps).
- Auto-sized grid columns with a number as `ignoreHeaders` no longer fail, and count the header up to that width (Pro.Extensions).
- The **Favorite Views** button is shown again in page grids. It was missing since 10.13.0, when the title of these grids moved to the page header. See [Favorite Views](../startsharp/features/favorite-views.md).

## Breaking Changes and Upgrading

`DefaultUserMentionService.Find` now gives only the users that `Search` offers to the author. If you derive from it and your `Search` doesn't find users by their usernames, override `Find` too, or mentions of them become plain text. If you implement `IUserMentionService` yourself, check that `Find` has the same limits as `Search`, as the users it gives are now notified.

If a dialog of yours has tabs in its own template, the addons, e.g. **History** and **Notes**, are now tabs after them instead of toolbar buttons or menu items. To leave one out, set `args.cancel` in the handler of `DialogAddons.enableAutoRegister`. See [Dialog Addons](../dialogs/dialog-addons.md).

If you have dashboard widgets or dataset forms of your own, change `DashboardIconEditor` to `IconEditor`, and `DatasetPermissionItem` to `PermissionKeyItem`. Both are now in the `Serenity.Pro.Extensions` namespace. If you changed the texts of `DatasetPermissionTexts`, like *Logged-in Users (?)*, change them again under `Controls.Pro.PermissionKeys`.

### Moving to Serenity.Pro.Apps

1. Replace the references of `Serenity.Pro.Meeting` and `Serenity.Pro.WorkLog` in the project file with one of `Serenity.Pro.Apps`.
2. If you had only one of them, turn the other one off under `FeatureToggles` in `appsettings.json`, or it adds its menu and tables. Use `"WorkLog": false` if you only had Meeting, and `"Organization": false`, which also turns off Meeting, if you only had Work Log.
3. Change `@serenity-is/pro.meeting` and `@serenity-is/pro.worklog` to `@serenity-is/pro.apps` in your imports.
4. Change `PermissionKeys` of `Serenity.Pro.WorkLog` to `WorkLogPermissionKeys`, as both modules had a class with this name. The permissions themselves are the same.
5. Build your own libraries again if they use these modules.

If you have your own copy of one of these projects, turn that module off in the package. The setting has no effect on your copy, unless it also has the `AppsFeatureKeys` attributes.

### The New Meetings Page

- A migration adds new columns to the tables of the module. Decisions that have a responsible person or a due date become action items.
- The address `/Meeting/Meeting` opens the new page. `MeetingGrid` and `MeetingDialog` are still there if your own pages use them.
- The existing meetings and types stay open to everybody with the `Meeting:General` permission.
- `MeetingListHandler` now has `MeetingListRequest` as its request type. Change it if you derive from it.

- Add `services.AddMeetingNotifications();` after `services.AddNotifications();` in `Startup.cs` for the notifications and calendar invitations of the meetings. A migration adds the columns that they need.
- A migration adds the `MeetingSeries` table, and `SeriesId` and `SeriesIndex` columns to `Meetings`, for repeating meetings.

### Adding the Notifications to an Existing Project

1. Add `services.AddNotifications();` to `Startup.cs`. It also needs `AddBackgroundJobs()`, which sends the emails. The tables are created by a migration.
2. Add `Modules/Common/script-init/notifications-init.ts` from the template, which calls `Notifications.enable()`, and import it in the `index.ts` beside it.
3. Add the button with the `s-notifications-bell` class to the header in `Views/Shared/_Sidebar.cshtml`, as in the template.
4. Set `EnvironmentSettings:SiteExternalUrl` to the address of your site, so that the emails have a link.

With only the first step, the users already get emails of mentions. To start without emails, turn them off for the type:

```json
"Notifications": {
  "Types": {
    "EntityNotes.Mention": { "Channels": { "Email": "Off" } }
  }
}
```
