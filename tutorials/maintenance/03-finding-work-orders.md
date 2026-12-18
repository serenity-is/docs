# Finding Work Orders

A maintenance team has the same questions every morning: what is overdue, what is critical, and what is nobody working on? In this
chapter you answer them with the query bar, and save the answers for the next morning. Most of it works already, so there is little
code to write.

## Writing a Query

Open *Maintenance / Work Orders*, and click the search box above the grid. It is the **query bar** of StartSharp. It lists the fields you
can filter by, and suggests what can come next as you type: the fields, then the operators, then the values.

Type `status = `, with a space at the end. The list shows the statuses, from the enumeration of the last chapter. Type `comp`, and
press `Tab` to accept *Completed*, then `Enter` to apply the query.

Here are the questions of the morning:

| Question | Query |
| --- | --- |
| What is overdue? | `status != completed and due_date < today` |
| What is urgent? | `status != completed and priority in (high, critical)` |
| What is due in the next 7 days, or late? | `status != completed and due_date <= today+7` |
| What is nobody working on? | `status = open and assigned_to = empty` |
| What does Kevin have to do? | `status != completed and assigned_to = "Kevin Moore"` |
| What is wrong with the press? | `equipment = "Hydraulic Press"` |

The names of the fields are the titles of the columns, with `_` for the spaces. Text with spaces is written in quotes. Dates can be
relative, e.g. `today+7`, or a period, e.g. `due_date = this_week`.

When a query has a mistake, the bar tells what is wrong, and the grid keeps the last valid filter. Try `status = opne`:

```text
Unknown Status "opne". Use one of: Open, In Progress, Waiting for Parts, Completed.
```

<video alt="Finding the overdue work orders with a query" controls preload="metadata" poster="img/03-finding-work-orders/03a-writing-a-query-poster.webp" data-scene="img/03-finding-work-orders/03a-writing-a-query.scene.json">
  <source src="img/03-finding-work-orders/03a-writing-a-query.mp4" type="video/mp4" />
</video>

The question mark at the end of the bar explains the language. [Grid Query Bar](../../startsharp/features/grid-query-bar.md) has all
of it.

## Searching by the Equipment

The bar is also a search box: a word without an operator searches the records. Type `forklift`, and press `Enter`. There are no
records, although two work orders are about the forklift.

That is because the search only looks at the fields with a `[QuickSearch]` attribute, and Sergen adds it to the name field only, which
is the title here. Add it to the name of the equipment in `WorkOrderRow.cs`, and add the serial number below it, as technicians often
read it from the machine:

```csharp
[DisplayText("Equipment"), Origin(jEquipment, nameof(EquipmentRow.Name)), QuickSearch]
public string? EquipmentName { get => fields.EquipmentName[this]; set => fields.EquipmentName[this] = value; }

[DisplayText("Serial No"), Origin(jEquipment, nameof(EquipmentRow.SerialNo)), QuickSearch]
public string? EquipmentSerialNo { get => fields.EquipmentSerialNo[this]; set => fields.EquipmentSerialNo[this] = value; }
```

The serial number doesn't need a column in the grid to be searched.

<video alt="Searching the work orders by their equipment" controls preload="metadata" poster="img/03-finding-work-orders/03b-searching-by-the-equipment-poster.webp" data-scene="img/03-finding-work-orders/03b-searching-by-the-equipment.scene.json">
  <source src="img/03-finding-work-orders/03b-searching-by-the-equipment.mp4" type="video/mp4" />
</video>

Build and run the application. Now `forklift` finds its two work orders, and `HPR-0117` the ones of the hydraulic press. You can
also mix words and conditions:

```text
forklift status != completed
```

## Quick Filters

Not everybody likes to type. Add quick filters for the status and the technician, in `WorkOrderColumns.cs`:

<a id="work-order-columns-03-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight, Width(50)]
    public int? WorkOrderId { get; set; }
    [EditLink, Width(260)]
    public string? Title { get; set; }
    [Width(180)]
    public string? EquipmentName { get; set; }
    [SortOrder(1)]
    public DateTime? DueDate { get; set; }
    [Width(140), QuickFilter]
    public WorkOrderStatus? Status { get; set; }
    public WorkOrderPriority? Priority { get; set; }
    [Width(130), QuickFilter]
    public string? AssignedUserDisplayName { get; set; }
    public DateTime? CompletedDate { get; set; }
}
```

They are shown under the bar, and work together with it. The filter of the technician is the same list as in the dialog, although the
property is a name: the grid knows that it belongs to `AssignedUserId`, and filters by the ID.

<video alt="Adding quick filters for the status and the technician" controls preload="metadata" poster="img/03-finding-work-orders/03c-quick-filters-poster.webp" data-scene="img/03-finding-work-orders/03c-quick-filters.scene.json">
  <source src="img/03-finding-work-orders/03c-quick-filters.mp4" type="video/mp4" />
</video>

## Filtering from the Headers

The columns can be filtered from their headers too. Point at the header of **Priority**, click the button that appears at its end, and
then the funnel at the top of the menu. Check *High* and *Critical*, and click **OK**. The query bar now has the filter as text:

```text
priority in (High, Critical)
```

<video alt="Filtering by the priority from its column header" controls preload="metadata" poster="img/03-finding-work-orders/03d-filtering-from-the-headers-poster.webp" data-scene="img/03-finding-work-orders/03d-filtering-from-the-headers.scene.json">
  <source src="img/03-finding-work-orders/03d-filtering-from-the-headers.mp4" type="video/mp4" />
</video>

So the headers are also a way to learn the language: filter with the mouse, and read what it wrote.

The filter of a date column, such as **Due Date**, starts with a condition instead of a list of values, e.g. a period like this month.

## Saving a Query

Nobody wants to type the same query every morning:

1. Apply the query `status != completed and due_date < today`.
2. Click the bar again, and choose **Save this query…** at the end of the list.
3. Enter `Overdue` as the name, and click **Save**.

Clear the bar, and click it. *Overdue* is in the list, under **Saved queries**, and you can also find it by typing a part of its name.

<video alt="Saving the query of the overdue work orders" controls preload="metadata" poster="img/03-finding-work-orders/03e-saving-a-query-poster.webp" data-scene="img/03-finding-work-orders/03e-saving-a-query.scene.json">
  <source src="img/03-finding-work-orders/03e-saving-a-query.mp4" type="video/mp4" />
</video>

As `today` is the day the query runs, not the day you saved it, it is right every morning. The saved queries belong to the user, and are
kept in the database, so each technician has their own, in every browser they use.

The grid also remembers the last query, so the list is the same when you come back to the page.

Next: [Seeing More in the Grid](04-seeing-more-in-the-grid.md).
