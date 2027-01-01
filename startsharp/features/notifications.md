# Notifications

The bell in the header tells users what needs their attention, e.g. that a colleague mentioned them in a note. What they
don't read in the application in 10 minutes can also be sent to them by email. Your application can publish its own
notifications.

![The notifications panel under the bell of the header, with a mention in a note on an order](img/notifications.png)

The notifications are a feature of Pro.Extensions, and new StartSharp projects have them set up.

## The Panel

The bell shows the number of the unread notifications. A click opens the panel, which has three tabs: **Inbox**,
**Mentions** and **Archive**.

- Clicking a notification marks it as read and opens its record, on the **Notes** tab for a note.
- Opening the panel marks nothing as read. Each row has buttons to mark it as read or unread, and to archive it. **Mark all
  as read** is for the selected tab.
- Archiving a notification can be undone for 10 seconds. Later it can be moved back from the **Archive** tab.
- The arrow keys, Home and End move between the tabs and the rows, and Escape closes the panel. On a phone it covers the
  screen.

A page checks for new notifications every minute while it is visible. The open pages of a browser tell each other, so the
number is the same in all of them. These checks, and the new notifications that appear in a panel that is open, don't keep
a user signed in.

## What Is Notified

The [Notes on Records](entity-notes.md) use the notifications:

| Type | Key | Email by default |
|---|---|---|
| Someone mentions you in a note. | `EntityNotes.Mention` | Yes |
| Someone replies in a conversation that you started or replied to. | `EntityNotes.Reply` | No |
| A user you mentioned could not be notified, when this is not known as you save the note. | `EntityNotes.NotNotified` | Never |

Nobody is notified about what they write themselves. Editing a note notifies only the users who are mentioned for the
first time, or again after they were removed from the note. When a note is deleted, its notifications are taken back, and
the emails that are still waiting are not sent. They come back when the note is restored, but only for the users that its
author can still mention.

### Who Is Not Notified

- **A user that the author can't mention.** The list of mentions in the editor is not a limit by itself, as a request can
  be made by hand with any username. So each mention is looked up again with `IUserMentionService` when the note is saved.
  One of a user that the service doesn't offer to the author becomes plain text. Nobody is notified of it, and the author is
  not told either, as that would show that the user exists. The same goes for replies: a participant that the author
  can't mention isn't notified. This is checked when a note is saved or restored, and not again before the email goes out.
  See [Who Can Be Mentioned](entity-notes.md#who-can-be-mentioned).
- **A user who can't open the record.** They get nothing, not even that there was a mention, as that would show that the
  record exists. The author is told under the note as soon as it is saved, e.g. "Carl could not be notified", and can ask
  an administrator to give them access. It is checked as that user, with the retrieve handler of the row. If it can't be
  checked while the note is saved, it is checked in the background, and the author gets a notification instead.

It is checked again when the notification is read. A user who lost the permission still sees that there was a mention, e.g.
"on Order", but not the name or the ID of the record, the text of the note, or a link. If the name field of a row has a
read permission of its own, users without it see the ID instead of the name.

## Preferences

Users choose what they get, and how, in the **Notification settings**, which a button in the *Preferences* of their My Account page
opens. The gear in the panel opens them, too.

![The notification settings of the My Account page, with a switch for the application and one for email](img/notification-settings.png)

## Email

An email is sent when a notification is not read in the application in 10 minutes. It says who mentioned the user and on
which record, with a link. The text of the note is not in it, as emails may be read where the data should not be.
Set `EmailExcerpts` to `true` to include the start of the note.

> The emails are sent in the background, where there is no request to get the address of the site from. Set
> `EnvironmentSettings:SiteExternalUrl`, or they have no link.

They are sent by the *Send notifications* [background job](background-task-system.md) with the `IEmailSender` of the
application, so they are in the [Email Queue](batch-mail-queue.md) when that is used. An email that fails is tried again up
to five times. The email is in the language that the user last used the application in. An email has the same `Uid` each time
it is tried, so the queue doesn't take it twice, even when the server stops while it is sent.

## Settings

The settings are in the `Notifications` section:

| Setting | Default | |
|---|---|---|
| `DelayMinutes` | `10` | How long a notification waits to be read before it is sent by email. |
| `EmailExcerpts` | `false` | Whether the emails have the start of the note. |
| `MaxPerSenderInHour` | `50` | How many emails one user can cause in an hour, see below. `0` turns the limit off. |
| `PollInterval` | `60` | The seconds between two checks of a page, at least 10. With `0` a page only checks when it opens. |
| `RetentionDays` | `180` | How long notifications are kept. `0` keeps them forever. |
| `ArchiveRetentionDays` | `30` | How long archived ones are kept. |
| `Types` | | The settings of the types, by their keys. |

One user can cause up to 50 emails with mentions in an hour, for all the people they mention together. For other notifications, e.g. a changed
meeting, the limit is for each person who gets them. The ones over the limit are only shown in the application.

A type can be turned off, or its channels changed. A channel can be `On` or `Off`, which the users can change, `Required`,
which they can't turn off, or `Unavailable`:

```json
"Notifications": {
  "DelayMinutes": 30,
  "Types": {
    "EntityNotes.Reply": { "Enabled": false },
    "EntityNotes.Mention": { "Channels": { "Email": "Required" } }
  }
}
```

## Setup

An application needs these, which the StartSharp template has:

1. `services.AddNotifications();` in `Startup.cs`, and `AddBackgroundJobs()`.
2. `Notifications.enable();` in a script that runs at startup, `Modules/Common/script-init/notifications-init.ts` in the
   template.
3. The button of the bell in the header of `Views/Shared/_Sidebar.cshtml`:

```html
<li>
    <button type="button" class="@prefix-link s-notifications-bell"
        title="@Serenity.Pro.Extensions.NotificationTexts.Title.ToString(Localizer)">
        <i class="@prefix-icon fa fa-bell" aria-hidden="true"></i>
    </button>
</li>
```

`Notifications.enable` has a `trigger` option for another button, and a `settingsUrl` option for another page of the
preferences.

The notifications are in the `ntf_Messages`, `ntf_Recipients`, `ntf_Deliveries` and `ntf_Preferences` tables, which a
migration of Pro.Extensions creates in the database of the `ProNotifications` connection key. The key falls back to
`ProExtensions`, and then to `Default`. The `NotificationMigrations` feature key turns the migration off.

> In a public demo, where visitors can write notes, add `services.RemoveAll<INotificationChannel>();` after
> `AddNotifications`, so that they can't cause emails.

## Publishing Your Own

A notification has a type, which is a class that gives its text. Its data should be IDs rather than texts, as a text would
be shown as it was when it was published:

```cs
public class OrderAssignedData
{
    public int OrderID { get; set; }
}

public class OrderAssignedNotification : NotificationType<OrderAssignedData>
{
    public const string TypeKey = "Northwind.OrderAssigned";

    public override string Key => TypeKey;
    public override string Title => "Orders assigned to you";
    public override string Icon => "fa fa-shopping-cart";

    protected override NotificationContent Render(NotificationMessage message, OrderAssignedData data,
        IRequestContext context)
    {
        // the arguments are shown in bold
        return new(NotificationText.Format("{0} assigned {1} to you", message.ActorName, message.EntityTitle));
    }
}
```

Register it in `Startup.cs`:

```cs
services.AddNotificationType<OrderAssignedNotification>();
```

The text is also shown to a user who can no longer open the record. Use `EntityTitle` for the record, as it then only has the
name of the type, e.g. "Order". Put anything else about the record in the `Excerpt` of the content, which is not shown to
such a user.

Then publish it with the unit of work, e.g. in a save handler, so that nothing is published when the save fails:

```cs
publisher.Publish(UnitOfWork, new Notification(OrderAssignedNotification.TypeKey, new OrderAssignedData { OrderID = id })
{
    UserIds = [employeeUserId],
    ActorUserId = User.GetIdentifier(),
    EntityType = "Northwind.Order",
    EntityId = id.ToInvariant(),
    SourceKey = "OrderAssigned:" + id
});
```

- `publisher` is an `INotificationPublisher`, which you can inject.
- A notification with an `EntityType` and `EntityId` opens that record, and only the users who can read it get it. Override
  `CanSee` of the type to decide otherwise. Without a record, set the `Url` of the content to open a page.
- With a `SourceKey`, a user gets a notification of that source only once. `Withdraw` takes it back, and `Restore` gives it
  again. Publish it again for a user who could not open the record before, and they get it if they now can.
- If you only have a connection, pass it instead of the unit of work. Nothing is published when its transaction is rolled
  back, even when the notifications are in another database.
- The user who causes it gets no notification.
- Emails are off by default for a type. Override `GetChannelMode` to turn them on, and `GetDelay` for another delay.

In the page, `Notifications.refresh()` checks for new ones at once, e.g. after an action that causes one for the user.

### Other Channels

To send the notifications another way, e.g. by SMS, implement `INotificationChannel` and register it with
`services.AddNotificationChannel<SmsNotificationChannel>()`. It gets a column in the preferences once a type or the settings
turn it on. It has 4 minutes to send one. If the server stops while one is sent, it is sent again, so if your provider takes
an ID to leave out duplicates, give it the `DeliveryId`.

## Cleanup

The *Clean up notifications* job deletes the old notifications every six hours, as the retention settings say.
