# Asking the Assistant

Not every question has a page or a chart. In this last chapter you let the users ask in their own words, e.g. "Which machine had the most
problems this year?".

> The AI assistant needs the **Business** edition of StartSharp or above, and an API key of a model provider, which charges you for
> the questions. If you don't have them, you can skip this chapter. The application is complete without it.

## Turning It On

The template has the assistant, but it is off. Turn it on in `appsettings.json`, and choose a connection for it:

```json
"AIAssistant": {
  "Enabled": true,
  "AIConnection": "Claude"
}
```

*Claude* is one of the connections in the `AIConnections` section of the same file. Select another one there if you prefer.

Don't write the key to this file, as it goes to your source control. Set it in an environment variable with the name of the
connection, in the console where you run the application:

```powershell
$env:AIConnections__Claude__ApiKey = "your key"
```

## Choosing What It Can Read

The assistant can't read anything until you allow it, property by property. Add `[AIAssistantData]` to the class in `EquipmentRow.cs`:

```csharp
[AIAssistantData]
public sealed partial class EquipmentRow : Row<EquipmentRow.RowFields>, IIdRow, INameRow
```

And to the class in `WorkOrderRow.cs`, with what it can't guess from the names:

```csharp
[AIAssistantData(Description = "A work order is open until its status is Completed, and overdue when it is open and its due date has passed.")]
public sealed partial class WorkOrderRow : Row<WorkOrderRow.RowFields>, IIdRow, INameRow
```

Then add `[AIAssistantInclude]` to the properties it may read, like this:

```csharp
[DisplayText("Due Date")]
[AIAssistantInclude]
public DateTime? DueDate { get => fields.DueDate[this]; set => fields.DueDate[this] = value; }
```

Add it to these:

| Row | Properties |
| --- | --- |
| `EquipmentRow` | `SerialNo`, `Category`, `Location`, `PurchaseDate` |
| `WorkOrderRow` | `Description`, `Status`, `Priority`, `ReportedDate`, `DueDate`, `CompletedDate`, `EquipmentName`, `AssignedUserDisplayName` |

The ID and the name of a record are always included.

<video alt="The assistant is turned on, and the attributes are added to the two rows" controls preload="metadata" poster="img/12-asking-the-assistant/12a-choosing-what-it-can-read-poster.webp" data-scene="img/12-asking-the-assistant/12a-choosing-what-it-can-read.scene.json">
  <source src="img/12-asking-the-assistant/12a-choosing-what-it-can-read.mp4" type="video/mp4" />
</video>

> What the assistant reads is sent to the provider of the model. Think of it when you choose the properties, e.g. whether a description
> may have something private.

## Asking

Build and run the application, and open the work orders. The header has an **Assistant** button now. Click it, or press `Ctrl+J`, and ask:

- Which machine had the most work orders?
- What is Maria working on, and which one is the most urgent?
- How many critical work orders were completed last month?

The work orders in an answer are links that open them. The assistant also knows the page: filter the list, and ask "How many of these
are critical?".

<video alt="The assistant answers two questions about the work orders, with links to them" controls preload="metadata" poster="img/12-asking-the-assistant/12b-asking-poster.webp" data-scene="img/12-asking-the-assistant/12b-asking.scene.json">
  <source src="img/12-asking-the-assistant/12b-asking.mp4" type="video/mp4" />
</video>

It only reads. It can't assign or complete a work order, and it doesn't find anything that the user who asks may not see.

The technicians don't have the button yet, as every question costs something. Give the *Technician* role the **AI Assistant** permission on
the *Roles* page if they should have it.

[AI Assistant](../../startsharp/features/ai-assistant.md) has the limits you can set, and the other providers.

## What You Have Built

You started with two tables. The maintenance team now has an application that finds, assigns and discusses the work, tells the technicians
what is new and what is late, remembers who changed what, and shows it all on one page.

Much of it was not code that you wrote, but features that you turned on and pointed at your data. Some things to try next:

- The cost of a work order, from the total of its parts, in the grid and on the dashboard
- Work orders that repeat, e.g. the yearly inspection, with another background job
- A role that can only report problems
