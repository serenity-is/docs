# Notes and Mentions

"Is the valve in stock?" "It comes on Monday." Conversations like this end up in emails, and nobody finds them a month later. In this
chapter they get a place in the work order.

## Turning the Notes On

Add the `[EntityNotes]` attribute to the classes in `WorkOrderRow.cs` and `EquipmentRow.cs`, below `[GlobalSearch]`:

```csharp
[EntityNotes]
```

You don't need a table or a service. The ones of the template work for any row with an ID.

## Adding a Tab

The notes are shown in a tab of the dialog, but the dialogs of this application have no tabs yet. Without them, *Notes* is an item in the
**⋯** menu of the dialog. Put the fields of the form on a tab, and the notes get one next to it.

Add the `[Tab]` attribute to the first property in `WorkOrderForm.cs`:

```csharp
[Tab("General")]
public string? Title { get; set; }
```

And in `EquipmentForm.cs`:

```csharp
[Tab("General")]
public string? Name { get; set; }
```

A tab goes on until the next `[Tab]`, so all the fields are on it.

<video alt="Turning on the notes, and putting the form on a tab" controls preload="metadata" poster="img/07-notes-and-mentions/07a-turning-the-notes-on-poster.webp" data-scene="img/07-notes-and-mentions/07a-turning-the-notes-on.scene.json">
  <source src="img/07-notes-and-mentions/07a-turning-the-notes-on.mp4" type="video/mp4" />
</video>

## Writing a Note

Build and run the application, and open the work order *Brakes are weak with a full load*. It has three tabs now: *General*, *Notes* and
*History*. The last one is the subject of chapter 9.

1. Open the **Notes** tab, and click the box.
2. Type `@mar`. The list offers *Maria Lopez*. Press `Enter` to accept her.
3. Go on with `the brake pads are in stock, can you change them today?`.
4. Press `Ctrl+Enter`, or click **Comment**.

<video alt="Writing a note that mentions a technician" controls preload="metadata" poster="img/07-notes-and-mentions/07b-writing-a-note-poster.webp" data-scene="img/07-notes-and-mentions/07b-writing-a-note.scene.json">
  <source src="img/07-notes-and-mentions/07b-writing-a-note.mp4" type="video/mp4" />
</video>

The others can reply to a note, or react to it with an emoji. A note is saved at once, so you don't need to save the work order.

## What Maria Sees

Impersonate Maria as you did with Kevin in chapter 2, or sign in as her in another browser. After a moment, the bell in the header has
a number on it. Click it, and then the message, to open the work order.

<video alt="The bell of the technician, and the note it opens" controls preload="metadata" poster="img/07-notes-and-mentions/07c-what-maria-sees-poster.webp" data-scene="img/07-notes-and-mentions/07c-what-maria-sees.scene.json">
  <source src="img/07-notes-and-mentions/07c-what-maria-sees.mp4" type="video/mp4" />
</video>

Only the users who can read a work order can read its notes. If you mention someone who can't, they are not told, and you see under the
note that they could not be notified.

[Notes on Records](../../startsharp/features/entity-notes.md) explains who can write, edit and delete notes, and how to limit who can be
mentioned.

Next: [Telling the Technician](08-telling-the-technician.md).
