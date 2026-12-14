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

## Other Improvements

- **Addon tabs in more dialogs.** The **Notes** and **History** tabs are now also tabs in a dialog that has the tabs in its own template, like the customer dialog of the Northwind sample. They were buttons or menu items there (@serenity-is/corelib).
- **Notes of customers.** The customers of the Northwind sample now have the notes with replies, reactions and mentions, both in their dialog and in the details beside the list. The customer dialog also has a new form with tabs, like the order dialog (StartSharp).
- **Larger notes.** The texts and the icons of the notes and of the side pane of dialogs are a bit larger (Pro.Extensions).
- **Dialog tabs.** Use `selectDialogTab` to open a tab of a dialog by its key, also when the tab is added after the dialog loads. The `DialogTab` of an [entity link](../framework/entity-links.md#opening-a-link) now works with these too (@serenity-is/extensions).
- **Background requests.** Add `[PassiveRequest]` to a service action that your pages call by themselves, e.g. every minute, and its calls don't keep the user signed in. See [Sessions](../framework/accounts.md#sessions) (Serenity.Extensions).
- **No duplicate emails.** Set the new `Uid` of `EmailSendOptions` when you may have to send an email again without knowing whether it was sent. The email queue doesn't add an email that it already has (Serenity.Extensions, Pro.Extensions).
- **AI connections.** Describe your AI providers once, each with its own key and model, and choose one by name for the assistant and for AI translation. Switching can't send the key of one provider to another. See [AI Connections](../startsharp/features/ai-assistant.md#ai-connections) (Pro.Extensions).
- **Limits for AI translation.** Set how many requests, texts and characters the AI translation can use, for a minute and for a day, to control its cost. They are off by default. See [Limits](../startsharp/features/translations-languages.md#limits) (Pro.Extensions).
- **Settings for one application.** Start an environment variable with the name of your project, e.g. `StartSharp_SmtpSettings__Host`, to set a value only for that application. It also overrides `appsettings.machine.json`. Existing projects need [one line in `Program.cs`](../framework/configuration.md#environment-variables) (StartSharp, Serene).
- **After a commit.** If you only have the connection, use the `Committed` event of its [transaction](../framework/data-access/sql-connections.md#unitofwork-and-iunitofwork) to do something after the commit (Serenity.Net.Services).

## Bug Fixes

- Emails rendered from a view in the background, e.g. in a job, no longer fail with "Cannot resolve scoped service" (Serenity.Extensions).
- Pinned date range filters of a grid are no longer wider than the grid on phones (Pro.Extensions).
- The averages of whole number fields in the footers and groups of grids now have decimals on SQL Server and Firebird. They were cut to a whole number, e.g. 23 instead of 23.8 (Pro.Extensions).
- The AI translate buttons in the **Localizations** tab of dialogs translate each text. They repeated the translation of the first text for 3 hours (Pro.Extensions).
- The **Favorite Views** button is shown again in page grids. It was missing since 10.13.0, when the title of these grids moved to the page header. See [Favorite Views](../startsharp/features/favorite-views.md).

## Breaking Changes and Upgrading

`DefaultUserMentionService.Find` now gives only the users that `Search` offers to the author. If you derive from it and your `Search` doesn't find users by their usernames, override `Find` too, or mentions of them become plain text. If you implement `IUserMentionService` yourself, check that `Find` has the same limits as `Search`, as the users it gives are now notified.

If a dialog of yours has tabs in its own template, the addons, e.g. **History** and **Notes**, are now tabs after them instead of toolbar buttons or menu items. To leave one out, set `args.cancel` in the handler of `DialogAddons.enableAutoRegister`. See [Dialog Addons](../dialogs/dialog-addons.md).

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
