# Searching Everywhere

The phone rings: "It's about the machine with HPR-0117 on it." You are on another page, perhaps in the middle of something. In this
chapter you find the machine from wherever you are.

## The Search Box

The box in the header is the **global search** of StartSharp. Press `Ctrl+K` to open it from anywhere. It already finds the pages:
type `equip`, and press `Enter`.

It doesn't find your records yet, as you decide which ones can be searched.

## Making the Records Searchable

Add the `[GlobalSearch]` attribute to the class in `EquipmentRow.cs`, below the other ones:

```csharp
[GlobalSearch(DisplayFields = [nameof(SerialNo), nameof(Location)])]
public sealed partial class EquipmentRow : Row<EquipmentRow.RowFields>, IIdRow, INameRow
```

And to the class in `WorkOrderRow.cs`:

```csharp
[GlobalSearch(DisplayFields = [nameof(EquipmentName), nameof(AssignedUserDisplayName)], ValueField = nameof(Status))]
public sealed partial class WorkOrderRow : Row<WorkOrderRow.RowFields>, IIdRow, INameRow
```

- The search looks at the `[QuickSearch]` fields, the same ones as the query bar. That is why the serial number works here too.
- `DisplayFields` are shown under the name of a record, and `ValueField` at the end of the line.

## Opening a Record in Place

When you choose a record, the search opens its dialog. But a page only loads the scripts of its own dialogs, so for another one the
browser goes to the page of that record first.

You can let every page load your dialogs when they are needed. Add `LazyLoadInclude` to the class in `EquipmentDialog.tsx`:

```tsx
import { EntityDialog, type LazyLoadInclude } from "@serenity-is/corelib";
import { EquipmentForm, EquipmentRow, EquipmentService } from "../../ServerTypes/Maintenance";

export class EquipmentDialog extends EntityDialog<EquipmentRow, any> implements LazyLoadInclude {
```

And in `WorkOrderDialog.tsx`:

```tsx
import { EntityDialog, type LazyLoadInclude } from "@serenity-is/corelib";
import { WorkOrderForm, WorkOrderRow, WorkOrderService } from "../../ServerTypes/Maintenance";

export class WorkOrderDialog extends EntityDialog<WorkOrderRow, any> implements LazyLoadInclude {
```

The interface has no members. It tells the build to list the dialog in the pages, with a script that is only loaded when someone opens
the dialog. The dashboard in chapter 11 uses this too.

> The build may not notice this when you change only TypeScript files. Build with `dotnet build --no-incremental` then.

<video alt="Making the equipment and the work orders searchable" controls preload="metadata" poster="img/06-searching-everywhere/06a-making-records-searchable-poster.webp" data-scene="img/06-searching-everywhere/06a-making-records-searchable.scene.json">
  <source src="img/06-searching-everywhere/06a-making-records-searchable.mp4" type="video/mp4" />
</video>

## Trying It

Build and run the application. Stay on the home page, press `Ctrl+K`, and try these:

| Type | It finds |
| --- | --- |
| `forklift` | The forklift, and its two work orders |
| `HPR-0117` | The hydraulic press, and its work orders |
| `#7` | The records with the number 7 |
| `work order: brakes` | Only work orders |
| `new work` | The *New Work Order* command |

<video alt="Finding a machine by its serial number from another page" controls preload="metadata" poster="img/06-searching-everywhere/06b-finding-a-machine-poster.webp" data-scene="img/06-searching-everywhere/06b-finding-a-machine.scene.json">
  <source src="img/06-searching-everywhere/06b-finding-a-machine.mp4" type="video/mp4" />
</video>

`Enter` opens a record over the page you are on, and `Ctrl+Enter` opens it in a new tab. The command comes with the attribute, for the
users who can add a work order. When the box is empty, it lists the records that you opened last.

Users only find what they may read. [Global Search](../../startsharp/features/global-search.md) explains the rest, e.g. how to add your
own commands.

Next: [Notes and Mentions](07-notes-and-mentions.md).
