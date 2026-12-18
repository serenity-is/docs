# Statuses, Technicians and Parts

In this chapter the numbers get names, the work orders get a technician, and the parts of a job are edited right in the dialog of
its work order.

## Naming the Numbers

An enumeration gives names to the numbers in the database. Add these three files, the first one to the
`Modules/Maintenance/Equipment` folder, and the others to `Modules/Maintenance/WorkOrder`.

`EquipmentCategory.cs`:

<a id="equipment-category-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

[EnumKey("Maintenance.EquipmentCategory")]
public enum EquipmentCategory
{
    [DescriptionText("Machine Tool")]
    MachineTool = 1,
    Vehicle = 2,
    Building = 3,
    Lifting = 4
}
```

`WorkOrderStatus.cs`:

<a id="work-order-status-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

[EnumKey("Maintenance.WorkOrderStatus")]
public enum WorkOrderStatus
{
    Open = 1,
    [DescriptionText("In Progress")]
    InProgress = 2,
    [DescriptionText("Waiting for Parts")]
    WaitingForParts = 3,
    Completed = 4
}
```

`WorkOrderPriority.cs`:

<a id="work-order-priority-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance;

[EnumKey("Maintenance.WorkOrderPriority")]
public enum WorkOrderPriority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Critical = 4
}
```

Then use them in place of `int` in the rows. In `EquipmentRow.cs`, change the type of the category. While you are there, let users
find a machine by its serial number, and upload its photo:

```csharp
[DisplayText("Serial No"), Size(30), NotNull, QuickSearch]
public string? SerialNo { get => fields.SerialNo[this]; set => fields.SerialNo[this] = value; }

[DisplayText("Category"), NotNull]
public EquipmentCategory? Category { get => fields.Category[this]; set => fields.Category[this] = value; }
```

```csharp
[DisplayText("Photo"), Size(200)]
[ImageUploadEditor(FilenameFormat = "Equipment/Photo/~")]
public string? Photo { get => fields.Photo[this]; set => fields.Photo[this] = value; }
```

In `WorkOrderRow.cs`, change the status and the priority, and give them the values that a new work order starts with:

```csharp
[DisplayText("Status"), NotNull, DefaultValue(WorkOrderStatus.Open)]
public WorkOrderStatus? Status { get => fields.Status[this]; set => fields.Status[this] = value; }

[DisplayText("Priority"), NotNull, DefaultValue(WorkOrderPriority.Normal)]
public WorkOrderPriority? Priority { get => fields.Priority[this]; set => fields.Priority[this] = value; }
```

The columns and the form have the types too. In both `EquipmentColumns.cs` and `EquipmentForm.cs`, change the category, and remove
the `Photo` property from the columns, as it only shows the name of a file there:

```csharp
public EquipmentCategory? Category { get; set; }
```

The work order classes change a little more, so you will replace them below.

<video alt="Adding the enumerations, and using them in the rows" controls preload="metadata" poster="img/02-statuses-technicians-and-parts/02a-naming-the-numbers-poster.webp" data-scene="img/02-statuses-technicians-and-parts/02a-naming-the-numbers.scene.json">
  <source src="img/02-statuses-technicians-and-parts/02a-naming-the-numbers.mp4" type="video/mp4" />
</video>

## Choosing the Equipment

In the dialog of a work order, the equipment is still a number to type. `ServiceLookupEditor` makes it a list that searches the
equipment on the server as you type. Change the property in `WorkOrderRow.cs`:

```csharp
[DisplayText("Equipment"), NotNull, ForeignKey(typeof(EquipmentRow)), LeftJoin(jEquipment)]
[TextualField(nameof(EquipmentName)), ServiceLookupEditor(typeof(EquipmentRow), InplaceAdd = true)]
public int? EquipmentId { get => fields.EquipmentId[this]; set => fields.EquipmentId[this] = value; }
```

- `InplaceAdd` adds a button next to the list, which opens the selected machine, or adds a new one, without leaving the work order.
- `ForeignKey(typeof(EquipmentRow))` is the same as the names of the table and the column that Sergen may have written, but the
  compiler checks it.

Change the name of the equipment too, so that the column has the title *Equipment*:

```csharp
[DisplayText("Equipment"), Origin(jEquipment, nameof(EquipmentRow.Name))]
public string? EquipmentName { get => fields.EquipmentName[this]; set => fields.EquipmentName[this] = value; }
```

## Choosing the Technician

Sergen knows that `AssignedUserId` is a user, and gave it a list of the users. But that list is only for the administrators, and
the technicians also need it, e.g. to hand a job over to a colleague.

First let them see the names of the users. Add a line to the attributes of `Modules/Administration/User/UserRow.cs`:

```csharp
[LookupScript(Permission = PermissionKeys.Security)]
[ServiceLookupPermission("Maintenance:General")]
```

With `ServiceLookupPermission`, the users who have `Maintenance:General` get the list of the users, but only with the fields that a
list needs: the ID, the username and the display name. They don't see the email addresses, and can't open the user pages.

Then use that list in `WorkOrderRow.cs`, and show the display name instead of the username:

```csharp
[DisplayText("Assigned To"), ForeignKey(typeof(Administration.UserRow)), LeftJoin(jAssignedUser)]
[TextualField(nameof(AssignedUserDisplayName))]
[ServiceLookupEditor(typeof(Administration.UserRow), TextField = nameof(Administration.UserRow.DisplayName))]
public int? AssignedUserId { get => fields.AssignedUserId[this]; set => fields.AssignedUserId[this] = value; }
```

Replace the `AssignedUserUsername` property at the end of the row with this one:

```csharp
[DisplayText("Assigned To"), Origin(jAssignedUser, nameof(Administration.UserRow.DisplayName))]
public string? AssignedUserDisplayName { get => fields.AssignedUserDisplayName[this]; set => fields.AssignedUserDisplayName[this] = value; }
```

Rename it in `WorkOrderColumns.cs` too, so that the project builds:

```csharp
[Width(130)]
public string? AssignedUserDisplayName { get; set; }
```

<video alt="Choosing the equipment and the technician from lists" controls preload="metadata" poster="img/02-statuses-technicians-and-parts/02b-choosing-from-lists-poster.webp" data-scene="img/02-statuses-technicians-and-parts/02b-choosing-from-lists.scene.json">
  <source src="img/02-statuses-technicians-and-parts/02b-choosing-from-lists.mp4" type="video/mp4" />
</video>

## Creating the Parts Table

A repair needs parts, and a work order can have any number of them. Add the migration
`DefaultDB_20261218_1200_WorkOrderParts.cs`:

<a id="work-order-parts-migration-snippet"></a>
```csharp
using FluentMigrator;

namespace MaintenanceTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261218_1200)]
public class DefaultDB_20261218_1200_WorkOrderParts : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("WorkOrderParts")
            .WithColumn("WorkOrderPartId").AsInt32().IdentityKey(this)
            .WithColumn("WorkOrderId").AsInt32().NotNullable()
                .ForeignKey("FK_WorkOrderParts_WorkOrderId", "WorkOrders", "WorkOrderId")
            .WithColumn("PartName").AsString(100).NotNullable()
            .WithColumn("Quantity").AsDecimal(18, 2).NotNullable()
            .WithColumn("UnitPrice").AsDecimal(18, 2).NotNullable();
    }
}
```

Nobody looks at a part without its work order, so this table needs neither a page nor a service of its own, only a row class.
Generate it in two steps:

1. Run the application once, so that it creates the table, and stop it.
2. Generate only the row:

```bash
dotnet sergen g --connection-key Default --table dbo.WorkOrderParts --module Maintenance --identifier WorkOrderPart --permission Maintenance:General --what R
```

> These are the answers to the questions that Sergen asks, given in the command. `--what R` is the same as leaving only **Row**
> selected.

In the new `WorkOrderPartRow.cs`, replace the quantity and the price, and add the total of the line after them:

```csharp
[DisplayText("Quantity"), Size(18), Scale(2), NotNull, DefaultValue(1), AlignRight]
public decimal? Quantity { get => fields.Quantity[this]; set => fields.Quantity[this] = value; }

[DisplayText("Unit Price"), Size(18), Scale(2), NotNull, DisplayFormat("#,##0.00"), AlignRight]
public decimal? UnitPrice { get => fields.UnitPrice[this]; set => fields.UnitPrice[this] = value; }

[DisplayText("Line Total"), Expression("(T0.[Quantity] * T0.[UnitPrice])"), MinSelectLevel(SelectLevel.List)]
[DisplayFormat("#,##0.00"), AlignRight]
public decimal? LineTotal { get => fields.LineTotal[this]; set => fields.LineTotal[this] = value; }
```

`LineTotal` is not in the table. The database calculates it when the parts are read.

Then add the list of the parts to the end of `WorkOrderRow.cs`:

```csharp
[DisplayText("Parts"), MasterDetailRelation(nameof(WorkOrderPartRow.WorkOrderId)), NotMapped]
public List<WorkOrderPartRow>? PartList { get => fields.PartList[this]; set => fields.PartList[this] = value; }
```

`MasterDetailRelation` does the work on the server: the parts are loaded with their work order, and are saved and deleted with it, in
the same transaction.

<video alt="Creating the table of the parts, and its row" controls preload="metadata" poster="img/02-statuses-technicians-and-parts/02c-creating-the-parts-poster.webp" data-scene="img/02-statuses-technicians-and-parts/02c-creating-the-parts.scene.json">
  <source src="img/02-statuses-technicians-and-parts/02c-creating-the-parts.mp4" type="video/mp4" />
</video>

## Editing the Parts in the Grid

In the [Movie Database](../movies/10-keeping-record-of-the-cast.md) tutorial, a line of a master-detail grid is edited in a
dialog of its own. That is a lot of clicks for a part with three fields. `GridEditController` of StartSharp edits the cells in their
place instead, as in a spreadsheet.

It needs the columns first. Add `WorkOrderPartColumns.cs` to the `Modules/Maintenance/WorkOrderPart` folder:

<a id="work-order-part-columns-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderPartRow), CheckNames = true)]
public class WorkOrderPartColumns
{
    [Width(200)]
    public string? PartName { get; set; }
    [Width(100)]
    public decimal? Quantity { get; set; }
    [Width(100)]
    public decimal? UnitPrice { get; set; }
    [Width(120)]
    public decimal? LineTotal { get; set; }
    [RowEditActionsColumn]
    public object? RowEditActions { get; set; }
}
```

`RowEditActions` is the column of the delete button of each line.

Build the project, which generates the TypeScript classes of the new columns and the row. Then add the editor,
`WorkOrderPartsEditor.ts`, to the same folder:

<a id="work-order-parts-editor-snippet"></a>
```ts
import { GridEditorBase } from "@serenity-is/extensions";
import { GridEditController } from "@serenity-is/pro.extensions";
import { WorkOrderPartColumns, WorkOrderPartRow } from "../../ServerTypes/Maintenance";

export class WorkOrderPartsEditor<P = {}> extends GridEditorBase<WorkOrderPartRow, P> {
    static override [Symbol.typeInfo] = this.registerEditor("MaintenanceTutorial.Maintenance.");

    protected override getColumnsKey() { return WorkOrderPartColumns.columnsKey; }
    protected override getRowDefinition() { return WorkOrderPartRow; }

    protected override afterInit() {
        super.afterInit();

        const fld = WorkOrderPartColumns.Fields;

        new GridEditController<WorkOrderPartRow>({
            grid: this,
            addRow: true,
            autoSave: true,
            addRowInit: item => {
                item.Quantity ??= 1;
            },
            editable: args => args.column.field !== fld.LineTotal,
            afterCommitEdit: ({ item }) => {
                item.LineTotal = (item.Quantity ?? 0) * (item.UnitPrice ?? 0);
            }
        });
    }

    // parts are added in the last row of the grid, so it needs no toolbar
    protected override getButtons(): any {
        return null;
    }
}
```

| Option | What it does here |
| --- | --- |
| `addRow` | Shows an empty row at the end. Typing in it adds a part. |
| `autoSave` | Keeps a change as soon as you leave the cell. It goes to the server with the work order, when that is saved. |
| `addRowInit` | Sets the quantity of a new part to 1. |
| `editable` | Leaves the total out, as it is calculated. |
| `afterCommitEdit` | Updates the total after each change, as the server is not asked until the work order is saved. |

See [Grid Edit Controller](../../startsharp/features/grid-edit-controller.md) for the other options.

## Putting the Dialog Together

Replace the content of `WorkOrderForm.cs`:

<a id="work-order-form-02-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderForm
{
    public string? Title { get; set; }
    [TextAreaEditor(Rows = 3)]
    public string? Description { get; set; }
    [HalfWidth(UntilNext = true)]
    public int? EquipmentId { get; set; }
    public int? AssignedUserId { get; set; }
    public WorkOrderStatus? Status { get; set; }
    public WorkOrderPriority? Priority { get; set; }
    [DefaultValue("today")]
    public DateTime? ReportedDate { get; set; }
    public DateTime? DueDate { get; set; }
    [ResetFormWidth, WorkOrderPartsEditor]
    public List<WorkOrderPartRow>? PartList { get; set; }
}
```

- `HalfWidth(UntilNext = true)` places the fields after it in two columns, until `ResetFormWidth`.
- `WorkOrderPartsEditor` is the attribute of the editor you have just written. The build generates it from the TypeScript class.
- `CompletedDate` is not in the form, as nobody should have to type it. The next section sets it.

A user may click **Save** while a cell of the parts is still being edited. Finish that edit first, in `WorkOrderDialog.tsx`:

<a id="work-order-dialog-02-snippet"></a>
```tsx
import { EntityDialog } from "@serenity-is/corelib";
import { WorkOrderForm, WorkOrderRow, WorkOrderService } from "../../ServerTypes/Maintenance";

export class WorkOrderDialog extends EntityDialog<WorkOrderRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("MaintenanceTutorial.Maintenance.");

    protected override getFormKey() { return WorkOrderForm.formKey; }
    protected override getRowDefinition() { return WorkOrderRow; }
    protected override getService() { return WorkOrderService.baseUrl; }

    protected form = new WorkOrderForm(this);

    protected override validateBeforeSave() {
        // a cell of the parts may still be open in its editor
        if (!this.form.PartList.getGrid().commitCurrentEdit())
            return false;
        return super.validateBeforeSave();
    }
}
```

Change the types in `WorkOrderColumns.cs` too:

```csharp
[Width(140)]
public WorkOrderStatus? Status { get; set; }
public WorkOrderPriority? Priority { get; set; }
```

## Setting the Completed Date

The completed date follows the status: it is the day a work order becomes *Completed*, and is empty again if the work order is
reopened. Do this on the server, in `RequestHandlers/WorkOrderSaveHandler.cs`, so that it works wherever the status is changed from:

<a id="work-order-save-handler-02-snippet"></a>
```csharp
using MyRow = MaintenanceTutorial.Maintenance.WorkOrderRow;

namespace MaintenanceTutorial.Maintenance.RequestHandlers;

[GenerateInterface]
public class WorkOrderSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IWorkOrderSaveHandler
{
    protected override async Task SetInternalFieldsAsync(CancellationToken cancellationToken = default)
    {
        await base.SetInternalFieldsAsync(cancellationToken);

        // the status is not in the request when only other fields are changed
        if (!Row.IsAssigned(MyRow.Fields.Status) || Row.Status == Old?.Status)
            return;

        Row.CompletedDate = Row.Status == WorkOrderStatus.Completed ? DateTime.Today : null;
    }
}
```

<video alt="Editing the parts in the grid of the dialog" controls preload="metadata" poster="img/02-statuses-technicians-and-parts/02d-editing-the-parts-poster.webp" data-scene="img/02-statuses-technicians-and-parts/02d-editing-the-parts.scene.json">
  <source src="img/02-statuses-technicians-and-parts/02d-editing-the-parts.mp4" type="video/mp4" />
</video>

## Adding the Technicians

Build and run the application, and sign in as `admin`. Create a role for the technicians first:

1. Open *Administration / Roles*, and click **Add role**.
2. Enter `Technician` as the name, and click **OK**.
3. On the **Permissions** tab, check *General* under **Maintenance**. The search box finds it when you type *maintenance*.
4. Click **Save changes**.

![The permission of the Technician role](img/02-statuses-technicians-and-parts/02-technician-role.webp)

You didn't define this permission anywhere. The page lists the keys that are used in the code, so it found the one in the attributes of
the rows.

Then add two technicians:

1. Open *Administration / User Management*, and click **Add user**.
2. Enter `kevin` as the username and `Kevin Moore` as the display name.
3. Select *Technician* in **Roles**, and enter a password of your choice.
4. Click **Add user**.
5. Do the same for `maria`, with the display name `Maria Lopez`.

## Trying It

Open the work order *Pressure drops while pressing*, and give it to Kevin. Then click the empty row under **Parts**, type
`Pressure valve`, press `Tab`, and go on with the quantity and the price. The total is calculated as you leave the price, and a new empty
row is ready for the next part. Save the work order when you are done.

<video alt="Assigning a work order and adding a part to it" controls preload="metadata" poster="img/02-statuses-technicians-and-parts/02e-parts-of-a-work-order-poster.webp" data-scene="img/02-statuses-technicians-and-parts/02e-parts-of-a-work-order.scene.json">
  <source src="img/02-statuses-technicians-and-parts/02e-parts-of-a-work-order.mp4" type="video/mp4" />
</video>

Assign a few more work orders to Kevin and Maria, as the next chapter looks for them.

To see what a technician sees, open Kevin in *User Management*, and click **Impersonate**. Confirm it with your own password, as it is a
sensitive action. You are now signed in as Kevin, and the *Administration* pages are gone. The *Maintenance* pages work as before, and
**Assigned To** lists the users, thanks to the `ServiceLookupPermission` above. Click **Return to my account** at the bottom of the
page when you are done.

Next: [Finding Work Orders](03-finding-work-orders.md).
