# Meeting Module

The Meeting module helps people run their meetings: see what is next, prepare the agenda, write the minutes, and follow up the actions. You can use it
as it is, or copy from it for your own application.

![The meetings page, with the upcoming meetings grouped by day](img/meetings.png)

## Meetings Page

The **Upcoming** view lists the meetings that are not over, and **Past** the others, the last one first. They are grouped by day, in the time zone of the
browser. A row shows the type, the place, the people and how many of them accepted, or attended if the meeting is over. A past meeting also shows its
open actions.

Search, filter by type or location, or turn on **My meetings** to see only the ones you organize, report or attend. This needs a contact that is linked to
your user, see [Organization & Contacts](organization-contacts-module.md).

## Calendar

The **Calendar** view shows all the meetings, also the past ones, by month, week or day, or as an agenda. They have the colors and icons of their types.

![The meetings in the calendar, with the small month and the meeting types beside it](img/meeting-calendar.png)

- Click a meeting to see its place, organizer and attendees, and to open it.
- Drag a meeting to another day, or to another time in the week and day views. If one of its people or its location is busy then, you get a
  warning after it is moved. Press Esc while dragging to leave it where it was.
- With the keyboard, use **Move one day earlier** and **Move one day later** after you open a meeting with Enter.
- Double-click a day or a time to add a meeting there.
- Click a type beside the calendar to hide its meetings, or a day in the small month to go to it.

You can only move the meetings that you can edit and that are not over or cancelled. A narrow screen, like the one of a phone, shows the agenda instead of
the month and the week.

## Page of a Meeting

Click a meeting to open its page. It has an address of its own, e.g. `/Meeting/Meeting#edit/12`, so you can send a link to it.

![The page of a meeting, with its agenda, minutes, decisions and action items](img/meeting-record.png)

| Card | What you can do there |
| --- | --- |
| Agenda | Add items with a duration. A warning shows when they take longer than the meeting. Drag the handle of an item to move it, or press Alt+↑ or Alt+↓ on it. |
| Minutes | Write them in the rich text editor. If somebody else changes the minutes while you write, yours are not saved over theirs. |
| Decisions | Record what was decided. |
| Action Items | Add what is left to do, with a person and a due date, and tick it when it is done. |
| Attendees | See who is coming, and set who attended after the meeting. |

Click an agenda item, a decision or an action to open its dialog, which has the other fields, the images and the attachments. The **Notes** tab is for
comments on the meeting, and **History** shows its changes.

The buttons at the top:

- **Join Call** opens the video link of the meeting. Only `https://` and `http://` links are accepted.
- **Copy Minutes** copies the whole meeting as plain text, e.g. for an email.
- **Print Minutes**, **Download Minutes (PDF)** and **Send Minutes...** are in the **...** menu, see [Printing and Sending the Minutes](#printing-and-sending-the-minutes).
- **Duplicate** opens a new meeting a week later, with the same people and agenda.
- **Cancel Meeting** asks for a reason. The meeting stays in the list as cancelled, and can be restored. A meeting that has agenda items or decisions can't
  be deleted, so cancel it instead.

## Printing and Sending the Minutes

The **...** menu of a meeting has three items for its minutes:

- **Print Minutes** opens them in a new tab, to print or save from the browser.
- **Download Minutes (PDF)** downloads them as a PDF, e.g. `Minutes Weekly Planning 2026-12-14.pdf`.
- **Send Minutes...** emails the PDF to the people in the meeting. Only the ones who can edit the meeting see it.

The minutes have the date, time, place, type, organizer and reporter of the meeting, then its attendees with their attendance, the agenda, the minutes,
the decisions, and the action items with who does them, their due date and whether they are done. The notes are not in them. The times are in the time
zone of your browser.

**Send Minutes...** lists the people in the meeting who have an email address: the attendees, the organizer and the reporter. All of them are ticked;
untick the ones who shouldn't get it. Each one gets an email with the PDF attached, and the action items assigned to them that are not done. The users
among them also get a notification in the app, without an email, as they already get one. The emails go through the email queue, with the purpose
`MeetingMinutes`.

Only the users who can see the meeting can print or download its minutes. The minutes are the `Meeting.Minutes` report, which
is unlisted, so no reports page shows it, with its view in
`Areas/Serenity.Pro.Apps/Meeting/MeetingMinutesReport.cshtml` of the package. To change how they look, add a view with the same path to your project.
The HTML written in the meeting is cleaned before it is put in the page: only text, lists, tables and web or email links stay, and the page loads nothing
from elsewhere.

The PDF is made by the HTML to PDF converter of the site, as the other PDF reports are.

## Repeating Meetings

Choose **Repeat** when you add a meeting to create a series of meetings:

- **Every Work Day**, Monday to Friday
- **Weekly**, or **Every 2 Weeks**, on the day of the first meeting
- **Monthly on the Same Day**, e.g. on the 15th, or **Monthly on the Same Weekday**, e.g. on the third Tuesday. A fifth weekday becomes the last one of
  the month.

Set the **Number of Meetings**, from 2 to 24, or **Until** a day, for at most 100 meetings. All of them are created at once, with the fields and the
attendees of the first one. They repeat at the same time of day in the time zone of the browser of the one who creates the series, also across daylight
saving time.

Each meeting of a series is a meeting of its own, with its own agenda, minutes, decisions and notes. The page of a meeting shows how it repeats, which one
of the series it is, and links to the one before and after it.

When you change the name, the type, the time, the location, the people or the privacy of a meeting of a series, you are asked whether the change is for
**This Meeting** or for **This and Following**. The following ones get the same change, and the ones that have no agenda get the agenda of the changed
one. A new time moves them by as much as this one moved, or, when you change the day of the first meeting, starts the series again from that day. A
meeting that was made longer or shorter alone keeps its length, and a cancelled one changes too, without telling anyone. Moving a
meeting in the calendar asks the same question, and so does **Cancel Meeting**. Restoring and deleting are only for one meeting.

**Add Meetings to the Series...** in the actions menu adds meetings after the last one, as copies of the meeting you are on, with its people and its agenda.
They are at the time that the last meetings were moved to.

The action items of earlier meetings that are not resolved yet are listed under **Open Actions of Earlier Meetings** on the later ones, so you can follow
them up and complete them there. They are not copied.

A series is a single repeating event in the calendars of the people in it. Its invitation has the repeat rule, leaves out the meetings that a person is
not in, or that are cancelled or deleted, and has the meetings that are changed as exceptions of the series. Each change sends the whole series again, so
calendars stay the same as the app.

To create a series from code, set `Repeat` with `RepeatCount` or `RepeatUntil` on a new `MeetingRow`, and `TimeZone` of `MeetingSaveRequest` to an IANA
time zone. Set `SeriesScope` of `MeetingSaveRequest` or `MeetingCancelRequest` to `Following` to change the following ones too. The service also has
`AddToSeries` and `ListEarlierActions`.

## Replies

The attendees that are linked to a user see **Are you coming?** on the page of the meeting, and reply with Accept, Maybe or Decline. Nobody else can reply
for them. Whoever can edit the meeting sets the reply of the attendees without a user, e.g. after a phone call.

When a meeting is moved to another time, the replies are reset, so everyone is asked again. The one who moves it keeps their reply. A new place or name,
or a change of a meeting that is over, keeps the replies.

## Notifications and Calendar Invitations

The people in a meeting are told what changes for them:

- **Invited or taken out.** When someone is added to a meeting, or taken out of it.
- **Time or place changed.** When the start, the end, the location or the video link changes, or a cancelled meeting is restored.
- **Cancelled.** With the reason.
- **Action assigned.** When an action of a meeting is assigned to someone.

Users get these as [notifications](notifications.md) under the bell. Their emails carry a calendar invitation (an `.ics` file), so the meeting lands in
their calendar, and its updates and cancellation change it there. Each user chooses which ones they get, and by which channel, in **My Account**. Only
the assigned actions are not emailed by default.

Attendees without a user have no inbox, so they get an email with the calendar invitation. When a save invites them, takes them out, or changes the time
or the place, the app asks **Send Updates?**, like a calendar does. Choose **Don't Send** to fix something without emailing anyone. The same question comes
up when you move a meeting in the calendar or restore it, and **Cancel Meeting** has a check box for it. Their replies in Outlook or Gmail go to the
organizer's mailbox, not into the app, so set their reply on the page of the meeting.

Nothing is sent about a meeting that is over, or about the changes of a cancelled one. The one who makes the change isn't told.

**Add to Calendar** in the actions menu of a meeting downloads its calendar file.

Someone who is assigned an action but can't see the meeting, e.g. a private one that they are not in, is not notified. Whoever assigns it sees a warning,
and can add them to the attendees.

Turn each kind off for the users in the **Meetings** group of the Settings page, or in `appsettings.json`:

```json
"DbSettings": {
  "Meeting": {
    "NotifyInvitations": true,
    "NotifyChanges": true,
    "NotifyCancellations": true,
    "NotifyActions": false
  }
}
```

A user can send up to 20 emails about meetings to the same person in an hour, counting invitations, updates and minutes. After that you see a
message, and can still save the meeting with **Don't Send**. Change the limit with `AttendeeEmailLimit`, or set it to `0` to turn it off.

They need `services.AddNotifications()` and `services.AddMeetingNotifications()` in `Startup.cs`, which the template has. Remove `IMeetingInvitationMailer`
from the services to never email the attendees without a user, e.g. in a demo.

## Conflicts

The dialog and the page of a meeting warn when one of its people, or its location, is already in another meeting at that time. This is only a warning, so
you can still save it. If you can't see the other meeting, it says that the person is busy, but not with what.

## Setup

The pickers of the meetings, e.g. the types, locations and contacts, read their services, not lookup scripts, so they load only what is
looked for, and each list applies the rights of the user. Users of the meetings can list the contacts with only their names and whether
they have a user; their emails and other fields, and the *Contacts* page, are for those with `Meeting:Contacts:Management`.

The meeting types, locations and agenda types are tabs of the **Setup** page, in the menu and as a button on the meetings page, for those
with the `Meeting:Management` permission. The tab is in the address, e.g. `Meeting/Setup/locations`, and an open record after it, e.g.
`Meeting/Setup/locations#edit/3`, so a link opens the same record. The old addresses of these lists, e.g. `Meeting/MeetingLocation#edit/3`,
take you to their tab.

![The setup page of meetings, with the locations tab](img/meeting-setup.png)

To add a list of your own as a tab, or to use your own grid for one, subclass `MeetingSetupPage`, override `getTabs`, and serve it from a
page of yours. `AppsSetupPage` of Pro.Apps is the base of both setup pages, which you can use for a module of your own too.

## Meeting Types

Each type can have its own rules. You need the `Meeting:Management` permission to change them.

![The dialog of a meeting type, with its duration, icon, color and who can see and edit its meetings](img/meeting-type.png)

| Field | Meaning |
| --- | --- |
| Default Duration | The length of a new meeting in minutes. It is an hour if empty. |
| Icon, Color | How its meetings look in the list and the calendar. |
| Privacy | **Open**, **Private by Default**, which ticks **Private** in a new meeting, or **Always Private**. |
| View Permission | Needed to see its meetings, for the ones who are not in the meeting. |
| Edit Permission | Needed to edit its meetings, for the ones who don't run the meeting. |

A permission can also be a role, e.g. `Role:Board`. Except for **Private by Default**, a change here also applies to the existing meetings of the type.

## Who Can See a Meeting

Everybody with the `Meeting:General` permission sees a meeting, unless it is private or its type has a view permission. The following always see it:

- the organizer, the reporter and the attendees, when their contact is linked to a user,
- the user who created it,
- users with the `Meeting:Management` permission.

This also applies to its agenda, decisions, notes, files (unless a `PathPermissions` rule of `FileReadAccess` allows their folder) and history, and to the search box, the dashboards and the AI assistant. For the others, the meeting
doesn't exist.

## Who Can Edit a Meeting

By default, everybody who sees a meeting can edit it. To limit this, choose a permission for **Edit Permission** in the **Meetings** group of the
[Settings page](../../framework/configuration.md#settings-in-the-database), or in a meeting type, which wins over the setting. You can also set it in `appsettings.json`:

```json
"DbSettings": {
  "Meeting": {
    "EditPermission": "Meeting:Management"
  }
}
```

The organizer, the reporter, the creator and users with the `Meeting:Management` permission can always edit. The others can still reply to the invitation, and
complete an action that is assigned to them.

## Customizing

The page is the `MeetingsPage` widget of `@serenity-is/pro.apps`. To change it, derive from it and the widgets it creates, and open yours in your own page:

```tsx
import { MeetingRecordView, MeetingsPage } from "@serenity-is/pro.apps";

class MyMeetingView extends MeetingRecordView {
    protected override getActions() {
        // no Duplicate in the menu
        return super.getActions().filter(x => x.key !== "duplicate");
    }
}

export class MyMeetingsPage extends MeetingsPage {
    protected override createRecordView(element: HTMLElement, meetingId: number) {
        return new MyMeetingView({ element: el => element.append(el), ...this.getRecordOptions(meetingId) }).init();
    }
}
```

Override `createCalendar` in the same way to use your own `MeetingCalendar`, e.g. with a `toEvent` that shows something else. For a calendar of other records, see
[Showing Records in a Calendar](page-components.md#showing-records-in-a-calendar).

`MeetingGrid` and `MeetingDialog` are still there for your own pages.

### Changing the Emails

The emails of the module are Razor views of the `Serenity.Pro.Apps` package, on the email layout of `Serenity.Extensions`. To change one, add a view
with the same path to your project, e.g. by copying it from the package's source:

| View | Sent | Model |
| --- | --- | --- |
| `~/Areas/Serenity.Pro.Apps/Meeting/MeetingInvitationEmail.cshtml` | To attendees without a user: an invitation, an update, a cancellation, or that they are taken out, with the calendar file | `MeetingInvitationEmailModel` |
| `~/Areas/Serenity.Pro.Apps/Meeting/MeetingMinutesEmail.cshtml` | By **Send Minutes...**, with the PDF and the open action items of the person | `MeetingMinutesEmailModel` |
| `~/Areas/Serenity.Pro.Apps/Meeting/MeetingMinutesReport.cshtml` | The minutes to print and the PDF | `MeetingMinutesData` |

The models have the texts ready to show, e.g. the time of the meeting in its time zone, and the meeting itself for anything else. The emails of the
notifications that users get are not among them, as they come from the notification system, with the shared `EmailMessage.cshtml` of
`Serenity.Extensions` for all kinds of notifications. To change how an email of the module is built, derive from `MeetingInvitationMailer` or
`MeetingSendMinutesHandler` and override `CreateModel` or `Render`.

## Sample Meetings

A migration can add 24 sample meetings around today, with their contacts, types and locations, to try the module or show it to others. It doesn't run
unless you ask for it, so add its tag in `AddMigratorServices` of `DataMigrations.cs`, after the line that sets `options.Tags`:

```csharp
options.Tags = [.. options.Tags, SampleDataAttribute.GetTag("Meeting")];
```

One of the contacts, Nancy Davolio, is linked to the **admin** user, so you have meetings to reply to. While the tag is there, the sample meetings are moved
forward a week at a time when the application starts. There is no button to remove them, so use it with a test database.

## Removing the Module

The module is in the `Serenity.Pro.Apps` package, together with the [Work Log module](work-log-module.md). To only use the other one, turn the
meetings off in `appsettings.json`:

```json
"FeatureToggles": {
  "Organization": false
}
```

This also turns off the contacts and the business units, as the `Meeting` feature needs the `Organization` feature. Use `"Meeting": false` to keep them.
Existing tables and their data are not deleted.

## See Also

- [Organization & Contacts Module](organization-contacts-module.md)
- [Work Log Module](work-log-module.md)
