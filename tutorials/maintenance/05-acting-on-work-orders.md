# Acting on Work Orders

Every morning someone hands out the new work orders. Opening ten dialogs to choose the same technician ten times is not fun. In this
chapter you add a menu to the rows, and a bar that assigns or completes all the checked work orders at once.

## A Service for Many Records

Create `WorkOrderBulkUpdateRequest.cs` in the `Modules/Maintenance/WorkOrder` folder:

<a id="work-order-bulk-update-request-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

public class WorkOrderBulkUpdateRequest : ServiceRequest
{
    public List<int>? WorkOrderIds { get; set; }
    public int? AssignedUserId { get; set; }
    public WorkOrderStatus? Status { get; set; }
}
```

And add a method to the end of the class in `WorkOrderEndpoint.cs`:

```csharp
[HttpPost, AuthorizeUpdate(typeof(MyRow))]
public async Task<ServiceResponse> BulkUpdate(IUnitOfWork uow, WorkOrderBulkUpdateRequest request,
    [FromServices] IWorkOrderSaveHandler handler, CancellationToken cancellationToken = default)
{
    foreach (var id in request.WorkOrderIds ?? [])
    {
        var row = new MyRow();
        if (request.AssignedUserId != null)
            row.AssignedUserId = request.AssignedUserId;
        if (request.Status != null)
            row.Status = request.Status;

        await handler.UpdateAsync(uow, new SaveRequest<MyRow> { EntityId = id, Entity = row }, cancellationToken);
    }

    return new ServiceResponse();
}
```

It calls the save handler for each record, rather than updating the table itself. So the rules of the handler apply here too: the
completed date is set, and the rules that you add in the next chapters will also run.

All of them are saved in one unit of work. If one can't be saved, none of them is.

## A Dialog to Choose the Technician

The form of the dialog has only one field. Create `WorkOrderAssignForm.cs`:

<a id="work-order-assign-form-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderAssignForm
{
    [Required]
    public int? AssignedUserId { get; set; }
}
```

The editor and the title come from the row, as the form is based on it. The row doesn't require a technician, but this form does.

Build the project to generate the types, and create `WorkOrderAssignDialog.tsx`:

<a id="work-order-assign-dialog-snippet"></a>
```tsx
import { PropertyDialog } from "@serenity-is/corelib";
import { WorkOrderAssignForm } from "../../ServerTypes/Maintenance";

export interface WorkOrderAssignDialogOptions {
    count: number;
    onAssign: (userId: number) => void;
}

export class WorkOrderAssignDialog extends PropertyDialog<any, WorkOrderAssignDialogOptions> {
    static override [Symbol.typeInfo] = this.registerClass("MaintenanceTutorial.Maintenance.");

    protected override getFormKey() { return WorkOrderAssignForm.formKey; }

    protected form = new WorkOrderAssignForm(this);

    protected override getInitialDialogTitle() {
        return this.options.count === 1 ? "Assign Work Order" : `Assign ${this.options.count} Work Orders`;
    }

    protected override okClickValidated() {
        this.options.onAssign(Number(this.form.AssignedUserId.value));
        super.okClickValidated();
    }
}
```

A `PropertyDialog` shows a form with **OK** and **Cancel** buttons. Unlike an entity dialog it doesn't save anything, so it gives the
chosen user to the code that opened it.

<video alt="A service that updates many work orders, and a dialog to choose the technician" controls preload="metadata" poster="img/05-acting-on-work-orders/05a-a-service-for-many-records-poster.webp" data-scene="img/05-acting-on-work-orders/05a-a-service-for-many-records.scene.json">
  <source src="img/05-acting-on-work-orders/05a-a-service-for-many-records.mp4" type="video/mp4" />
</video>

## The Menu and the Bar

Replace the content of `WorkOrderGrid.tsx`:

<a id="work-order-grid-05-snippet"></a>
```tsx
import { confirmDialog, EntityDialogTexts, EntityGrid, notifySuccess, type AutoRegisterArgs } from "@serenity-is/corelib";
import { CheckedRowActionsBar, RowActionsMixin, RowDetailsMixin, type CheckedRowActionsBarOptions, type RowActionsMixinOptions, type RowDetailsMixinOptions } from "@serenity-is/pro.extensions";
import { WorkOrderColumns, WorkOrderRow, WorkOrderService, WorkOrderStatus, type WorkOrderBulkUpdateRequest } from "../../ServerTypes/Maintenance";
import { WorkOrderAssignDialog } from "./WorkOrderAssignDialog";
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
        else if (args.pluginType === RowActionsMixin) {
            const options = args.options as Partial<RowActionsMixinOptions<WorkOrderRow>>;
            options.actions = [{
                title: "Open",
                icon: "fa-pencil",
                onClick: row => this.editItem(row.WorkOrderId)
            }, {
                title: "Assign…",
                icon: "fa-user",
                onClick: row => this.assign([row.WorkOrderId])
            }, {
                title: "Mark as completed",
                icon: "fa-check",
                visible: row => row.Status !== WorkOrderStatus.Completed,
                onClick: row => this.complete([row.WorkOrderId])
            }, {
                title: "Delete…",
                icon: "fa-trash",
                kind: "danger",
                separator: true,
                onClick: row => confirmDialog(EntityDialogTexts.DeleteConfirmation, async () => {
                    await WorkOrderService.Delete({ EntityId: row.WorkOrderId });
                    this.refresh();
                }, { defaultButton: "no" })
            }];
        }
        else if (args.pluginType === CheckedRowActionsBar) {
            (args.options as CheckedRowActionsBarOptions).actions = [{
                title: "Assign…",
                icon: "fa-user",
                kind: "primary",
                onClick: (_, state) => this.assign(state.keys.map(Number))
            }, {
                title: "Mark as completed",
                icon: "fa-check",
                onClick: (_, state) => this.complete(state.keys.map(Number))
            }];
        }
    }

    private assign(ids: number[]) {
        new WorkOrderAssignDialog({
            count: ids.length,
            onAssign: userId => this.bulkUpdate({ WorkOrderIds: ids, AssignedUserId: userId }, "assigned")
        }).dialogOpen();
    }

    private complete(ids: number[]) {
        this.bulkUpdate({ WorkOrderIds: ids, Status: WorkOrderStatus.Completed }, "completed");
    }

    private async bulkUpdate(request: WorkOrderBulkUpdateRequest, action: string) {
        await WorkOrderService.BulkUpdate(request);
        const count = request.WorkOrderIds.length;
        notifySuccess(`${count} work order${count === 1 ? "" : "s"} ${action}.`);
        this.rowSelector?.resetCheckedAndRefresh();
        this.refresh();
    }
}
```

The template enables both features too, and they wait for their actions:

- `RowActionsMixin` adds a menu to each row. `visible` hides *Mark as completed* for the work orders that are completed already.
- `CheckedRowActionsBar` shows a bar under the grid while some rows are checked.

Both call the same methods, with the ID of one record, or with the ones of the checked rows.

The rows need check boxes. Add a column for them to the top of the class in `WorkOrderColumns.cs`:

```csharp
[RowSelectionColumn, PinToStart]
public string? RowSelection { get; set; }
```

`PinToStart` keeps it in view when the grid is scrolled to the right.

<video alt="Adding a menu to the rows, and a bar for the checked ones" controls preload="metadata" poster="img/05-acting-on-work-orders/05b-the-menu-and-the-bar-poster.webp" data-scene="img/05-acting-on-work-orders/05b-the-menu-and-the-bar.scene.json">
  <source src="img/05-acting-on-work-orders/05b-the-menu-and-the-bar.mp4" type="video/mp4" />
</video>

## Trying It

Build and run the application, and open the work orders:

1. Point at a row, and click the **⋯** button at its end, or right click the row. Choose **Assign…**, and select a technician.
2. Check a few rows. The bar appears under the grid, and tells how many are checked.
3. Click **Assign…** in the bar, and select *Maria Lopez*. All of them are hers now.

<video alt="Assigning one work order from its menu, and three with the bar" controls preload="metadata" poster="img/05-acting-on-work-orders/05c-assigning-many-poster.webp" data-scene="img/05-acting-on-work-orders/05c-assigning-many.scene.json">
  <source src="img/05-acting-on-work-orders/05c-assigning-many.mp4" type="video/mp4" />
</video>

[Row Actions](../../startsharp/features/row-actions.md) has the other options of the menu and the bar.

Next: [Searching Everywhere](06-searching-everywhere.md).
