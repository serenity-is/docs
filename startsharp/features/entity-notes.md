# Notes on Records

The dialog of a record can have a **Notes** tab: a conversation of the users about that record. A note can be replied
to, reacted to with an emoji, and can mention other users with `@`. The tab shows the number of the notes beside its
title.

![The Notes tab of an order with notes, replies, reactions, a mention and the editor](img/entity-notes.png)

The notes are a feature of Pro.Extensions, and new StartSharp projects have it set up. The Order dialog of the
Northwind sample has the tab.

## Setup

An application needs three things, which the StartSharp template has:

1. `services.AddEntityNotes();` in `Startup.cs`.
2. An endpoint that delegates to `IEntityNotesHandler`, `Modules/Common/EntityNotes/EntityNotesEndpoint.cs` in the
   template. Its address is the `Service` setting, `Common/EntityNotes` by default.
3. `EntityNotesView.register();` in a script that runs at startup, `Modules/Common/script-init/dialogaddons-init.ts`
   in the template. The tab is a [dialog addon](../../dialogs/dialog-addons.md).

The notes are in the `note_Notes`, `note_Reactions` and `note_Mentions` tables, which a migration of Pro.Extensions
creates in the database of the `ProEntityNotes` connection key. The key falls back to `ProExtensions`, and then to
`Default`. The `EntityNotesMigrations` feature key turns the migration off.

## Which Records Have Notes

A row with `[EntityNotes]` has them:

```cs
[EntityNotes]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow
```

The settings can add or remove rows without changing their attributes, by the row identifier or the table name, where
`*` matches any text:

```json
"EntityNotes": {
  "Include": [ "Northwind.Customer", "Northwind.Product*" ],
  "Exclude": [ "Northwind.Region" ]
}
```

A row that `Exclude` names has no notes, whatever else says so. One that `Include` names has them, also when it has
`[EntityNotes(false)]`, which only takes back the attribute of a base class. The row needs an ID (`IIdRow`). A record
that is new has no Notes tab until it is saved.

## Settings

The settings are in the `EntityNotes` section:

| Setting | Default | |
|---|---|---|
| `Include`, `Exclude` | | Which rows have notes, see above. |
| `Service` | `Common/EntityNotes` | The base address of the services that the tab calls, or empty for no Notes tab. |
| `ModeratePermission` | `Administration:Security` | The permission to delete the notes of other users. |
| `Mentions` | `true` | Whether users can be mentioned. |
| `Reactions` | 👍 ❤️ 🎉 😄 👀 🙏 | The emojis to react with. An empty list turns the reactions off. |
| `MaxLength` | `20000` | The most characters of the HTML of a note. |

## Who Can Do What

- **Read and write**: the users who can read the record. Whoever can read the notes of a record can add one, reply and
  react.
- **Edit**: only the one who wrote a note changes its text. An edited note is marked as *edited*.
- **Delete**: the one who wrote it, and the users with `ModeratePermission`. The note is deleted at once, and the
  message that says so has an Undo.

Whether a user can read a record is asked from the default retrieve handler of its row. So the read permission of the
row applies, and so does what the behaviors of the handler apply, e.g. the filter of a tenant.

> A rule that only the endpoint of the row has does not apply to its notes, e.g. a permission on its `Retrieve` action,
> or a check in its code. For such a row, derive from `EntityNotesHandler`, override `AuthorizeRecord` with the same
> rule, and register your class as `IEntityNotesHandler` before `AddEntityNotes`.

## Deleted Notes

Notes are not removed from the table when they are deleted, only marked.

- A deleted note **without replies** is not shown any more.
- A deleted note **with replies** stays as *This note was deleted.*, without its text and its author, so that the
  replies of others are still there. The one who deleted it has a **Restore** link on it.
- Only the one who deleted a note can restore it, so an author can't bring back a note that a moderator deleted.

Deleted notes are not counted in the number on the tab.

## Mentions

Typing `@` in the editor offers users to mention. A mention is stored with the note, in `note_Mentions`.

The mentioned users are [notified](notifications.md) if they can open the record, and the author is told under the note who
could not be notified. When there is a new reply, the author of the note and the others who replied to it are notified
too.

### Who Can Be Mentioned

The users come from `IUserMentionService`. It is apart from `IUserListService`, which lists users for the ones who
manage them, as who can be mentioned is usually another set. The default, `DefaultUserMentionService`, gives any active
user, searched with `IUserListService`.

If your users should not all be shown to each other, e.g. with tenants or teams, register your own before
`AddEntityNotes`:

```cs
public class TenantMentionService(IUserListService userList, IUserRetrieveService userRetriever)
    : DefaultUserMentionService(userList, userRetriever)
{
    public override IEnumerable<IUserDefinition> Search(UserMentionContext context, string containsText, int take) =>
        base.Search(context, containsText, int.MaxValue).Where(x => SameTenant(context.RequestContext, x)).Take(take);
}

services.AddSingleton<IUserMentionService, TenantMentionService>();
```

- `Search` gives the users that the editor offers for the text that is typed.
- `Find` gives the user of a username when a note is saved, or null when they can't be mentioned. A note that is saved can
  name any username, so the default gives only a user that `Search` offers to the one who writes. If you implement the
  interface yourself, apply the same limits in both.
- `UserMentionContext` has the request context of the one who writes, and the type and the ID of the record, e.g. to
  offer only the users who can see that record.
- `IsAvailable` tells whether users can be searched at all. The default says no when the application has no
  `IUserListService`, and the editor then offers no mentions.

### What a Mention Shows

When a note is saved, the server writes what each mention shows: `@` and the display name of the user it names. A
mention of a user that can't be mentioned becomes plain text, and that user is not notified. So a note can't show one user
while it names another, or reach a user that its author can't see.

At most 20 usernames of a note are looked up, and a user is mentioned once per note. A mention inside another one is left
out, as the note doesn't show it.

## What a Note Can Have

Paragraphs, bold, italic, code, bulleted and numbered lists, quotes, links to web and mail addresses, and mentions.

The text of a note is HTML. The server rewrites it with an allowlist before it is saved (`CommentHtmlSanitizer`), and
the page does the same before it shows it, so anything else that is sent is left out with its text kept.

The editor is the rich text editor of the application (tiptap). Ctrl+Enter adds the note. Without the editor module,
a plain text area is used.

## Unsent Notes

A note that is written but not added counts as an unsaved change of the dialog. The dialog asks before it is closed,
or another record is loaded, with the same *Keep editing* and *Discard changes* buttons as for its form. It also asks
when it would close after a save, as saving the record does not add the note.

This needs the unsaved changes guard of the dialogs, which the StartSharp template turns on in
`Modules/Common/script-init/entitydialog-init.ts`.

## Customizing

`EntityNotesHandler` has the rules of the services, and its methods are virtual. Derive from it and register your class
as `IEntityNotesHandler` before `AddEntityNotes` to change them:

| Method | |
|---|---|
| `AuthorizeRecord` | Whether the user can have the record, see above. |
| `CanModerate` | Whether the user can delete the notes of others. |
| `NormalizeEntityId` | The form of the ID of a record that its notes are stored with. |
| `GetRowType` | The row type of an entity type, e.g. of `Northwind.Order`. |

`IEntityNotesPolicy` decides which rows have notes. Replace it to decide by something else than the attribute and the
settings.

To leave the tab out of one dialog, set `args.cancel` in the handler of `DialogAddons.enableAutoRegister` when
`args.addon.Key` is `Notes`.

## Using the Conversation Elsewhere

The conversation is a component of its own, `CommentThread`, which reads and writes through a source you give it. So
it can show other conversations than the notes of a record:

```tsx
new CommentThread(host, {
    source: {
        load: async () => ({ comments: await loadComments(issueId), reactions: ["👍", "🎉"] }),
        save: args => saveComment(issueId, args),
        delete: id => deleteComment(id)
    }
});
```

It offers only what the source has:

| Source member | Without it |
|---|---|
| `save` | Nothing can be written, edited or replied to. |
| `delete` | No delete button. |
| `restore` | No Undo after a delete, and no Restore on a deleted comment. |
| `react` | No reactions. |
| `searchMentions` | No mentions. |
| `replies: false` | No replies, when the source can save. |

`save` can give `{ id, notice }` instead of the ID of the comment. The `notice` is a text that is shown under the comment
to its author, e.g. who could not be notified of it.

`entityNotesSource(service, entityType, entityId)` is the source of the notes of a record, e.g. to show them outside a
dialog. `thread.hasDraft()` tells whether something is written that is not submitted.
