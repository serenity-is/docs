# Seeing More in the Grid

The grid has room for a few columns only. To read the description of a work order, or to see which parts were used, you have to open
its dialog. In this chapter you show them in the grid: the rows expand, and a card tells about the equipment.

## Expanding a Row

StartSharp has a mixin for rows that expand, and the template enables it for all the grids of entities. A grid only has to tell what
the details are.

Create `WorkOrderRowDetails.tsx` in the `Modules/Maintenance/WorkOrder` folder:

<a id="work-order-row-details-snippet"></a>
```tsx
import { formatDate, formatNumber, localText } from "@serenity-is/corelib";
import { WorkOrderPartRow, WorkOrderRow, WorkOrderService } from "../../ServerTypes/Maintenance";
import "./WorkOrderRowDetails.css";

const text = (field: keyof WorkOrderRow) => localText(`Db.${WorkOrderRow.localTextPrefix}.${field}`);
const partText = (field: keyof WorkOrderPartRow) => localText(`Db.${WorkOrderPartRow.localTextPrefix}.${field}`);
const money = (value: number) => formatNumber(value ?? 0, "#,##0.00");

export async function WorkOrderRowDetails(item: WorkOrderRow): Promise<HTMLElement> {
    // the parts are not in the list of the work orders, so ask for them when the row is expanded
    const order = (await WorkOrderService.Retrieve({ EntityId: item.WorkOrderId })).Entity;
    const parts = order.PartList ?? [];
    const total = parts.reduce((sum, part) => sum + (part.LineTotal ?? 0), 0);

    return <div class="work-order-details">
        <p>{order.Description || "No description."}</p>
        <p class="text-muted">{text("ReportedDate")}: {formatDate(order.ReportedDate)}</p>
        {parts.length > 0 && <table class="table table-sm">
            <thead>
                <tr>
                    <th>{partText("PartName")}</th>
                    <th class="text-end">{partText("Quantity")}</th>
                    <th class="text-end">{partText("UnitPrice")}</th>
                    <th class="text-end">{partText("LineTotal")}</th>
                </tr>
            </thead>
            <tbody>
                {parts.map(part => <tr>
                    <td>{part.PartName}</td>
                    <td class="text-end">{formatNumber(part.Quantity, "0.##")}</td>
                    <td class="text-end">{money(part.UnitPrice)}</td>
                    <td class="text-end">{money(part.LineTotal)}</td>
                </tr>)}
                <tr class="fw-bold">
                    <td colSpan={3}>Total</td>
                    <td class="text-end">{money(total)}</td>
                </tr>
            </tbody>
        </table>}
    </div> as HTMLElement;
}
```

It is a function that gets a record, and returns an element. It may be `async`, so it can call a service first. `Retrieve` is the
service of the dialog, so it also returns the parts.

`localText` gets the titles that you gave with `DisplayText` in the rows, so you don't write them again.

Add a small style file next to it, `WorkOrderRowDetails.css`:

<a id="work-order-row-details-css-snippet"></a>
```css
.work-order-details {
    max-width: 700px;
    padding: 12px 16px;
    --bs-table-bg: transparent;
}
```

Then give the function to the grid. Replace the content of `WorkOrderGrid.tsx`:

<a id="work-order-grid-04-snippet"></a>
```tsx
import { EntityGrid, type AutoRegisterArgs } from "@serenity-is/corelib";
import { RowDetailsMixin, type RowDetailsMixinOptions } from "@serenity-is/pro.extensions";
import { WorkOrderColumns, WorkOrderRow, WorkOrderService } from "../../ServerTypes/Maintenance";
import { WorkOrderDialog } from "./WorkOrderDialog";
import { WorkOrderRowDetails } from "./WorkOrderRowDetails";

export class WorkOrderGrid extends EntityGrid<WorkOrderRow> {
    static override [Symbol.typeInfo] = this.registerClass("MaintenanceTutorial.Maintenance.");

    protected override getColumnsKey() { return WorkOrderColumns.columnsKey; }
    protected override getDialogType() { return WorkOrderDialog; }
    protected override getRowDefinition() { return WorkOrderRow; }
    protected override getService() { return WorkOrderService.baseUrl; }

    protected override autoRegisteringPlugin(args: AutoRegisterArgs<any>) {
        super.autoRegisteringPlugin(args);

        if (args.pluginType === RowDetailsMixin) {
            const options = args.options as Partial<RowDetailsMixinOptions<WorkOrderRow>>;
            options.render = WorkOrderRowDetails;
        }
    }
}
```

StartSharp adds its features to a grid one by one, and calls `autoRegisteringPlugin` before each of them, so that the grid can set the
options. The details are only enabled for the grids that set `render`.

<video alt="Telling the grid what a row shows when it expands" controls preload="metadata" poster="img/04-seeing-more-in-the-grid/04a-details-of-a-row-poster.webp" data-scene="img/04-seeing-more-in-the-grid/04a-details-of-a-row.scene.json">
  <source src="img/04-seeing-more-in-the-grid/04a-details-of-a-row.mp4" type="video/mp4" />
</video>

Build and run the application, and open the work orders. Each row now has an arrow at its start. Click the one of *Pressure drops while
pressing*, which has the parts that you added in chapter 2. With the keyboard, `+` and `-` expand and collapse the active row.

<video alt="Expanding a work order to see its parts" controls preload="metadata" poster="img/04-seeing-more-in-the-grid/04b-expanding-a-row-poster.webp" data-scene="img/04-seeing-more-in-the-grid/04b-expanding-a-row.scene.json">
  <source src="img/04-seeing-more-in-the-grid/04b-expanding-a-row.mp4" type="video/mp4" />
</video>

[Expandable Row Details](../../startsharp/features/row-details.md) has the other options, e.g. to keep only one row open.

## A Summary of the Equipment

A technician who looks at a work order may ask if the machine has other problems too. You can show that in a **hover card**, which
opens when the pointer waits on the name of the equipment.

The card needs a service. Create the request and the response in the `Modules/Maintenance/Equipment` folder, first
`EquipmentSummaryRequest.cs`:

<a id="equipment-summary-request-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

public class EquipmentSummaryRequest : ServiceRequest
{
    public int? EquipmentId { get; set; }
}
```

Then `EquipmentSummaryResponse.cs`:

<a id="equipment-summary-response-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

public class EquipmentSummaryResponse : ServiceResponse
{
    public string? Name { get; set; }
    public string? SerialNo { get; set; }
    public string? Location { get; set; }
    public int OpenCount { get; set; }
    public int OverdueCount { get; set; }
    public DateTime? LastCompleted { get; set; }
}
```

And add a method to the end of the class in `EquipmentEndpoint.cs`:

```csharp
[HttpPost, AuthorizeRetrieve(typeof(MyRow))]
public async Task<EquipmentSummaryResponse> Summary(IDbConnection connection, EquipmentSummaryRequest request,
    CancellationToken cancellationToken = default)
{
    var response = new EquipmentSummaryResponse();
    var equipment = request.EquipmentId == null ? null :
        await connection.TryByIdAsync<MyRow>(request.EquipmentId, cancellationToken);
    if (equipment == null)
        return response;

    var fld = WorkOrderRow.Fields;
    var workOrders = await connection.ListAsync<WorkOrderRow>(q => q
        .Select(fld.Status, fld.DueDate, fld.CompletedDate)
        .Where(fld.EquipmentId == request.EquipmentId.Value), cancellationToken);
    var open = workOrders.Where(x => x.Status != WorkOrderStatus.Completed);

    response.Name = equipment.Name;
    response.SerialNo = equipment.SerialNo;
    response.Location = equipment.Location;
    response.OpenCount = open.Count();
    response.OverdueCount = open.Count(x => x.DueDate < DateTime.Today);
    response.LastCompleted = workOrders.Max(x => x.CompletedDate);
    return response;
}
```

`AuthorizeRetrieve` checks the read permission of the equipment, so this service is open to the same users as the dialog.

Build the project now. The build generates the TypeScript types of the service, which the card uses.

## The Hover Card

Create `EquipmentHoverCard.ts` in the same folder:

<a id="equipment-hover-card-snippet"></a>
```ts
import { formatDate } from "@serenity-is/corelib";
import { HoverCard, type HoverCardContent } from "@serenity-is/pro.extensions";
import { EquipmentService, type EquipmentSummaryResponse } from "../../ServerTypes/Maintenance";

export class EquipmentHoverCard extends HoverCard<{ idField?: string }, EquipmentSummaryResponse> {
    static override [Symbol.typeInfo] = this.registerRecordView("MaintenanceTutorial.Maintenance.");

    protected override load(key: any) {
        return EquipmentService.Summary({ EquipmentId: key }, null, this.quietServiceOptions());
    }

    protected override getContent(data: EquipmentSummaryResponse): HoverCardContent | null {
        if (!data?.Name)
            return null;

        return {
            title: data.Name,
            subtitle: [data.SerialNo, data.Location].filter(Boolean).join(" · "),
            status: data.OverdueCount ? { text: `${data.OverdueCount} overdue`, kind: "danger" } : null,
            stats: [
                { label: "Open work orders", value: String(data.OpenCount) },
                { label: "Last completed", value: formatDate(data.LastCompleted) || "—" }
            ]
        };
    }
}
```

- `load` gets the data by the ID of the equipment.
- `quietServiceOptions` leaves out the loading indicator and the error message, as the user didn't ask for anything yet.
- `getContent` tells what the card shows. The layout, and the avatar with the initials, are the ones of all hover cards.

Build the project once more. It generates an attribute for the card, like the one of the parts editor in chapter 2. Add it to the
equipment in `WorkOrderColumns.cs`:

```csharp
[Width(180), EquipmentHoverCard]
public string? EquipmentName { get; set; }
```

<video alt="A service for the summary of the equipment, and the card that shows it" controls preload="metadata" poster="img/04-seeing-more-in-the-grid/04c-a-card-for-the-equipment-poster.webp" data-scene="img/04-seeing-more-in-the-grid/04c-a-card-for-the-equipment.scene.json">
  <source src="img/04-seeing-more-in-the-grid/04c-a-card-for-the-equipment.mp4" type="video/mp4" />
</video>

Build and run the application, and point at *Hydraulic Press* in the list. The card shows its serial number and location, how many open
work orders it has, and that one of them is overdue.

<video alt="The card of a machine over the list" controls preload="metadata" poster="img/04-seeing-more-in-the-grid/04d-the-hover-card-poster.webp" data-scene="img/04-seeing-more-in-the-grid/04d-the-hover-card.scene.json">
  <source src="img/04-seeing-more-in-the-grid/04d-the-hover-card.mp4" type="video/mp4" />
</video>

You didn't tell the card which field has the ID. The column is from a join through `EquipmentId`, so it uses that.
[Hover Cards](../../startsharp/features/hover-cards.md) has more about them.

Next: [Acting on Work Orders](05-acting-on-work-orders.md).
